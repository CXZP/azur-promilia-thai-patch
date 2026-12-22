using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using AssetsTools.NET;
using AssetsTools.NET.Extra;

namespace AzurPromiliaThaiPatcher;

/// <summary>layout_rules.json: the Thai UI layout fixes, kept outside the .exe and the payload so a box can be fixed by
/// editing this file. Built by fontbuild/build_test_payload.py from AUTOSIZE, LAYOUT, LAYOUT_ONLY/PREFAB_LAYOUT_ONLY
/// and TRUNC_OFF.</summary>
public sealed class LayoutRules
{
    [JsonPropertyName("format")] public int Format { get; set; }
    [JsonPropertyName("version")] public string Version { get; set; } = "";
    [JsonPropertyName("autosize_min")] public double AutosizeMin { get; set; } = 0.6;
    [JsonPropertyName("prefabs")] public List<LayoutPrefab> Prefabs { get; set; } = new();
    [JsonPropertyName("layout")] public List<LayoutRule> Layout { get; set; } = new();

    public const int SupportedFormat = 1;

    public static LayoutRules? TryParse(byte[] json, out string? error)
    {
        try
        {
            var r = JsonSerializer.Deserialize<LayoutRules>(json);
            error = r == null ? "empty" : r.Format != SupportedFormat ? $"format {r.Format}" : r.Prefabs.Count == 0 ? "no prefabs" : null;
            return error == null ? r : null;
        }
        catch (JsonException e) { error = e.Message; return null; }
    }
}

/// <summary>One prefab the layout pass edits, by asset path, and which passes apply: without layout_only every TMP text
/// in it also gets auto-size; trunc_off turns TMP "Truncate" into plain overflow. Its bundle is d_&lt;path in lower
/// case, / as _, no extension&gt; unless "bundle" says otherwise; the game file is found by that bundle's CAB node.</summary>
public sealed class LayoutPrefab
{
    [JsonPropertyName("path")] public string Path { get; set; } = "";
    [JsonPropertyName("bundle")] public string? Bundle { get; set; }
    [JsonPropertyName("layout_only")] public bool LayoutOnly { get; set; }
    [JsonPropertyName("trunc_off")] public bool TruncOff { get; set; }

    [JsonIgnore] public string BundleName => !string.IsNullOrEmpty(Bundle) ? Bundle
        : "d_" + (Path.Contains('.') ? Path[..Path.LastIndexOf('.')] : Path).ToLowerInvariant().Replace('/', '_');
    [JsonIgnore] public string Name => LayoutLive.PrefabName(Path);
}

/// <summary>A field-by-field fix, matched by GameObject path suffix in every edited sub-bundle (as the build does);
/// "in" names the prefabs it was written for, so a box the game renamed is reported as prefab :: path.</summary>
public sealed class LayoutRule
{
    [JsonPropertyName("at")] public string At { get; set; } = "";
    [JsonPropertyName("ops")] public JsonElement Ops { get; set; }
    [JsonPropertyName("in")] public List<string> In { get; set; } = new();
}

/// <summary>A sub-bundle rebuilt with the layout fixes, for the default manifest record it replaces.</summary>
internal sealed record LiveBlob(int Record, string Name, byte[] Bytes, int Changed);

internal static class LayoutLive
{
    // bump when the edit logic changes, so cached outputs from an older app are not reused
    const string EngineVersion = "1";

    public static string PrefabName(string path)
    {
        var f = path.Replace('\\', '/');
        f = f[(f.LastIndexOf('/') + 1)..];
        int dot = f.LastIndexOf('.');
        return dot > 0 ? f[..dot] : f;
    }

    /// <summary>Finds each rule bundle in this game's manifest, edits it (or takes the cached result) and returns the
    /// new sub-bundles. A bundle the game renamed is left out; a box the game renamed is left out on its own.</summary>
    public static List<LiveBlob> Build(DefaultManifest mf, StringPool pool, GameBundleSource src, LayoutRules rules, byte[] rulesBytes,
        string? cacheDir, Func<int, bool>? recordIsForeign, Action<string> log, Action<int, int>? progress = null)
    {
        var rulesKey = Convert.ToHexString(SHA256.HashData(rulesBytes.Concat(Encoding.ASCII.GetBytes("|engine" + EngineVersion)).ToArray()))[..16];
        var rows = mf.FindAssets(pool, rules.Prefabs.Select(p => p.Path));
        var jobs = new List<(LayoutPrefab P, int Rec)>();
        var missingPages = new List<string>();
        var foreign = new List<string>();
        var noFile = new List<string>();
        foreach (var p in rules.Prefabs)
        {
            if (!rows.TryGetValue(p.Path, out var row)) { missingPages.Add(p.Name); continue; }
            int start = (int)mf.AssetBundleNumber(row) - 1;
            int? rec = mf.Locate(start, DefaultManifest.CabOf(p.BundleName), src.NodesOf);
            if (rec == null)
            {
                // the page is still listed: either its bundle file isn't on disk, or the game moved it out of reach
                if (start >= 0 && start < mf.RecordCount && src.FileOf(start) == null) noFile.Add(p.Name); else missingPages.Add(p.Name);
                continue;
            }
            if (recordIsForeign?.Invoke(rec.Value) == true) { foreign.Add(p.Name); continue; }
            jobs.Add((p, rec.Value));
        }
        foreach (var m in missingPages) log($"  ข้ามทั้งหน้า (เกมเปลี่ยนชื่อหรือย้ายหน้านี้): {m}");
        foreach (var m in foreign) log($"  ข้าม (ม็อดของ CPDD แก้หน้านี้อยู่ ใช้ของ CPDD): {m}");
        foreach (var m in noFile) log($"  ข้ามทั้งหน้า (ไม่พบไฟล์ของหน้านี้ในเกม — เกมอาจยังโหลดไม่ครบ): {m}");

        var results = new ConcurrentDictionary<int, (LiveBlob? Blob, List<string> Missing, bool Cached, string? Error)>();
        int done = 0;
        Parallel.ForEach(Enumerable.Range(0, jobs.Count), new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount / 2) }, k =>
        {
            var (p, rec) = jobs[k];
            try
            {
                var jp = src.Read(rec) ?? throw new IOException("อ่านไฟล์เกมไม่ได้หรือ CRC ไม่ตรง");
                var key = Convert.ToHexString(SHA256.HashData(jp))[..32] + "-" + rulesKey;
                if (cacheDir != null && TryCache(cacheDir, key) is { } hit)
                {
                    results[k] = (hit.Changed > 0 ? new LiveBlob(rec, p.BundleName, hit.Bytes, hit.Changed) : null, hit.Missing, true, null);
                }
                else
                {
                    var (bytes, changed, missing) = Apply(jp, p, rules);
                    if (cacheDir != null) SaveCache(cacheDir, key, bytes, changed, missing);
                    results[k] = (changed > 0 ? new LiveBlob(rec, p.BundleName, bytes, changed) : null, missing, false, null);
                }
            }
            catch (Exception e) { results[k] = (null, new List<string>(), false, e.Message); }
            progress?.Invoke(System.Threading.Interlocked.Increment(ref done), jobs.Count);
        });

        var outList = new List<LiveBlob>();
        int cached = 0, fields = 0;
        var missingBoxes = new List<string>();
        for (int k = 0; k < jobs.Count; k++)
        {
            var r = results[k];
            if (r.Error != null) { log($"  ข้ามทั้งหน้า {jobs[k].P.Name}: {r.Error}"); continue; }
            if (r.Cached) cached++;
            missingBoxes.AddRange(r.Missing);
            if (r.Blob != null) { outList.Add(r.Blob); fields += r.Blob.Changed; }
        }
        foreach (var m in missingBoxes.Distinct()) log($"  ข้ามกล่อง (หาไม่เจอในหน้านี้): {m}");
        log($"จัด layout ภาษาไทย {outList.Count}/{rules.Prefabs.Count} หน้า ({fields:N0} ช่อง" +
            (cached > 0 ? $", ใช้ผลเดิมที่เก็บไว้ {cached} หน้า" : "") +
            (missingBoxes.Count > 0 ? $", ข้าม {missingBoxes.Distinct().Count()} กล่อง" : "") + ")");
        return outList;
    }

    static (byte[] Bytes, int Changed, List<string> Missing)? TryCache(string dir, string key)
    {
        try
        {
            var b = Path.Combine(dir, key + ".bundle"); var j = Path.Combine(dir, key + ".json");
            if (!File.Exists(b) || !File.Exists(j)) return null;
            using var doc = JsonDocument.Parse(File.ReadAllBytes(j));
            var bytes = File.ReadAllBytes(b);
            if (!string.Equals(Convert.ToHexString(SHA256.HashData(bytes)), doc.RootElement.GetProperty("sha256").GetString(), StringComparison.OrdinalIgnoreCase)) return null;
            File.SetLastWriteTimeUtc(b, DateTime.UtcNow);
            return (bytes, doc.RootElement.GetProperty("changed").GetInt32(),
                    doc.RootElement.GetProperty("missing").EnumerateArray().Select(x => x.GetString()!).ToList());
        }
        catch (Exception e) when (e is IOException or JsonException or KeyNotFoundException or InvalidOperationException) { return null; }
    }

    static void SaveCache(string dir, string key, byte[] bytes, int changed, List<string> missing)
    {
        try
        {
            Directory.CreateDirectory(dir);
            File.WriteAllBytes(Path.Combine(dir, key + ".bundle"), bytes);
            File.WriteAllText(Path.Combine(dir, key + ".json"), JsonSerializer.Serialize(new
            { sha256 = Convert.ToHexString(SHA256.HashData(bytes)), changed, missing }));
        }
        catch (IOException) { }
    }

    /// <summary>Removes cached results older than a month that this install did not use.</summary>
    public static void PruneCache(string dir)
    {
        try
        {
            if (!Directory.Exists(dir)) return;
            foreach (var f in Directory.GetFiles(dir))
                if (File.GetLastWriteTimeUtc(f) < DateTime.UtcNow.AddDays(-30)) File.Delete(f);
        }
        catch (IOException) { }
    }

    /// <summary>The build's edits on one sub-bundle (fontbuild/build_test_payload.py: _apply_layout, then the auto-size
    /// pass of autosize_blobs with _height_driven_gos). Returns LZ4 UnityFS bytes, the number of objects written (the
    /// build's count) and the boxes of this prefab's rules that are not in it.</summary>
    public static (byte[] Bytes, int Changed, List<string> Missing) Apply(byte[] jpBundle, LayoutPrefab prefab, LayoutRules rules)
    {
        var plain = UnityFs.ToPlain(jpBundle);
        var am = new AssetsManager();
        try
        {
            var bun = am.LoadBundleFile(new MemoryStream(plain), prefab.BundleName);
            int dirIndex = Enumerable.Range(0, bun.file.BlockAndDirInfo.DirectoryInfos.Count).First(i => bun.file.IsAssetsFile(i));
            var inst = am.LoadAssetsFileFromBundle(bun, dirIndex, false);
            var infos = inst.file.AssetInfos;
            var byId = infos.ToDictionary(i => i.PathId);
            var orig = new Dictionary<long, AssetTypeValueField>();
            foreach (var info in infos)
                if (info.TypeId is 1 or 224 or 114)
                    try { orig[info.PathId] = am.GetBaseField(inst, info); } catch (Exception) { }
            var go = infos.Where(i => i.TypeId == 1 && orig.ContainsKey(i.PathId)).ToDictionary(i => i.PathId, i => orig[i.PathId]);
            var rt = infos.Where(i => i.TypeId == 224 && orig.ContainsKey(i.PathId)).ToDictionary(i => i.PathId, i => orig[i.PathId]);
            string PathOf(long r)
            {
                var parts = new List<string>();
                while (rt.TryGetValue(r, out var t) && go.TryGetValue(t["m_GameObject"]["m_PathID"].AsLong, out var g))
                {
                    parts.Add(g["m_Name"].AsString);
                    r = t["m_Father"]["m_PathID"].AsLong;
                }
                parts.Reverse();
                return string.Join("/", parts);
            }
            var paths = rt.Keys.ToDictionary(r => r, PathOf);
            var newData = new Dictionary<long, AssetTypeValueField>();
            var touched = new HashSet<long>();
            var names = new HashSet<string>(StringComparer.Ordinal) { prefab.Name };
            var missing = new List<string>();
            int changed = 0;
            AssetTypeValueField Fresh(long pid) => am.GetBaseField(inst, byId[pid]);   // the original values again
            float F(JsonElement e) => e.GetSingle();

            foreach (var rule in rules.Layout)
            {
                var ops = rule.Ops;
                bool any = false;
                foreach (var (r, pth) in paths)
                {
                    if (!(pth == rule.At || pth.EndsWith("/" + rule.At, StringComparison.Ordinal))) continue;
                    any = true;
                    var t = newData.TryGetValue(r, out var tt) ? tt : rt[r];   // one tree per RectTransform, as the build
                    if (ops.TryGetProperty("rect", out var q))
                    {
                        if (q.TryGetProperty("pivot_x", out var v)) t["m_Pivot"]["x"].AsFloat = F(v);
                        if (q.TryGetProperty("pos_x", out v)) t["m_AnchoredPosition"]["x"].AsFloat = F(v);
                        if (q.TryGetProperty("pos_y", out v)) t["m_AnchoredPosition"]["y"].AsFloat = F(v);
                        if (q.TryGetProperty("size_x", out v)) t["m_SizeDelta"]["x"].AsFloat = F(v);
                        if (q.TryGetProperty("size_y", out v)) t["m_SizeDelta"]["y"].AsFloat = F(v);
                        newData[r] = t; changed++;
                    }
                    if (!go.TryGetValue(t["m_GameObject"]["m_PathID"].AsLong, out var gobj)) continue;
                    foreach (var c in gobj["m_Component"]["Array"].Children)
                    {
                        long cid = c["component"]["m_PathID"].AsLong;
                        if (!byId.TryGetValue(cid, out var ci) || ci.TypeId != 114 || !orig.ContainsKey(cid)) continue;
                        var ct = Fresh(cid);
                        bool ch = false;
                        bool Has(string n) => !ct[n].IsDummy;
                        if (Has("m_HorizontalFit") && ops.TryGetProperty("csf_h", out var o1)) { ct["m_HorizontalFit"].AsInt = o1.GetInt32(); ch = true; }
                        if (Has("m_VerticalFit") && ops.TryGetProperty("csf_v", out o1)) { ct["m_VerticalFit"].AsInt = o1.GetInt32(); ch = true; }
                        if (Has("m_IgnoreLayout") && ops.TryGetProperty("le_min_w", out o1)) { ct["m_MinWidth"].AsFloat = F(o1); ch = true; }
                        if (Has("m_IgnoreLayout") && ops.TryGetProperty("le_min_h", out o1)) { ct["m_MinHeight"].AsFloat = F(o1); ch = true; }
                        if (Has("m_IgnoreLayout") && ops.TryGetProperty("le_pref_w", out o1)) { ct["m_PreferredWidth"].AsFloat = F(o1); ch = true; }
                        if (Has("m_Padding") && (ops.TryGetProperty("pad_left", out _) || ops.TryGetProperty("pad_bottom", out _)))
                        {
                            if (ops.TryGetProperty("pad_left", out o1)) ct["m_Padding"]["m_Left"].AsInt = o1.GetInt32();
                            if (ops.TryGetProperty("pad_bottom", out o1)) ct["m_Padding"]["m_Bottom"].AsInt = o1.GetInt32();
                            ch = true;
                        }
                        if (Has("m_ChildControlWidth") && ops.TryGetProperty("ctl_w", out o1)) { ct["m_ChildControlWidth"].AsBool = o1.GetInt32() != 0; ch = true; }
                        if (Has("m_Spacing") && Has("m_ChildControlWidth") && ops.TryGetProperty("spacing", out o1)) { ct["m_Spacing"].AsFloat = F(o1); ch = true; }
                        bool hasTmp = ops.TryGetProperty("tmp", out var tq);
                        if (Has("m_fontSize") && hasTmp)
                        {
                            if (tq.TryGetProperty("align", out o1)) ct["m_HorizontalAlignment"].AsInt = o1.GetInt32();
                            if (tq.TryGetProperty("valign", out o1)) ct["m_VerticalAlignment"].AsInt = o1.GetInt32();
                            if (tq.TryGetProperty("auto", out o1)) ct["m_enableAutoSizing"].AsBool = o1.GetInt32() != 0;
                            if (tq.TryGetProperty("wrap", out o1))
                            {
                                if (Has("m_enableWordWrapping")) ct["m_enableWordWrapping"].AsBool = o1.GetInt32() != 0;
                                if (Has("m_TextWrappingMode")) ct["m_TextWrappingMode"].AsInt = o1.GetInt32();
                            }
                            if (tq.TryGetProperty("cs", out o1)) ct["m_characterSpacing"].AsFloat = F(o1);
                            if (tq.TryGetProperty("ls", out o1)) ct["m_lineSpacing"].AsFloat = F(o1);
                            if (tq.TryGetProperty("ov", out o1)) ct["m_overflowMode"].AsInt = o1.GetInt32();
                            if (tq.TryGetProperty("text", out o1)) ct["m_text"].AsString = o1.GetString();
                            if (tq.TryGetProperty("fs", out o1))
                            {
                                ct["m_fontSize"].AsFloat = F(o1);
                                if (Has("m_fontSizeBase")) ct["m_fontSizeBase"].AsFloat = F(o1);
                            }
                            ch = true;
                        }
                        bool autoOn = !hasTmp || !tq.TryGetProperty("auto", out var av) || av.GetInt32() != 0;
                        if (Has("m_fontSize") && ch && ct["m_fontSize"].AsFloat != 0 && (!ct["m_enableAutoSizing"].AsBool || ops.TryGetProperty("min", out _)) && autoOn)
                        {
                            float fs = ct["m_fontSize"].AsFloat;
                            ct["m_enableAutoSizing"].AsBool = true;
                            ct["m_fontSizeMax"].AsFloat = fs;
                            double mn = ops.TryGetProperty("min", out var mv) ? mv.GetDouble() : rules.AutosizeMin;
                            ct["m_fontSizeMin"].AsFloat = (float)Math.Max(8.0, Math.Round(fs * mn, MidpointRounding.ToEven));
                        }
                        if (ch) { newData[cid] = ct; changed++; touched.Add(cid); }
                    }
                }
                if (!any && rule.In.Any(names.Contains))
                    missing.Add($"{string.Join(",", rule.In.Where(names.Contains))} :: {rule.At}");
            }

            if (!prefab.LayoutOnly)
            {
                // height-driven GameObjects: a vertical ContentSizeFitter on itself, or a parent layout that controls
                // child height; wrapping text there grows its box instead of shrinking
                var comps = new Dictionary<long, List<AssetTypeValueField>>();
                foreach (var i in infos.Where(i => i.TypeId == 114 && orig.ContainsKey(i.PathId)))
                {
                    var t = orig[i.PathId];
                    long g = t["m_GameObject"].IsDummy ? 0 : t["m_GameObject"]["m_PathID"].AsLong;
                    if (!comps.TryGetValue(g, out var l)) comps[g] = l = new();
                    l.Add(t);
                }
                var father = new Dictionary<long, long>();
                foreach (var t in rt.Values) father[t["m_GameObject"]["m_PathID"].AsLong] = t["m_Father"]["m_PathID"].AsLong;
                var rtGo = rt.ToDictionary(p => p.Key, p => p.Value["m_GameObject"]["m_PathID"].AsLong);
                static bool Truthy(AssetTypeValueField t, string n) =>
                    !t[n].IsDummy && (t[n].Value?.ValueType == AssetValueType.Bool ? t[n].AsBool : t[n].AsInt != 0);
                var heightDriven = new HashSet<long>();
                foreach (var (g, cs) in comps)
                {
                    if (cs.Any(c => Truthy(c, "m_VerticalFit"))) heightDriven.Add(g);
                    if (father.TryGetValue(g, out var f) && rtGo.TryGetValue(f, out var pg) && comps.TryGetValue(pg, out var pcs) &&
                        pcs.Any(c => Truthy(c, "m_ChildControlHeight"))) heightDriven.Add(g);
                }
                foreach (var i in infos)
                {
                    if (i.TypeId != 114 || touched.Contains(i.PathId) || !orig.ContainsKey(i.PathId)) continue;
                    var t = Fresh(i.PathId);
                    if (t["m_enableAutoSizing"].IsDummy || t["m_fontSize"].IsDummy || t["m_fontSize"].AsFloat == 0) continue;
                    var txt = t["m_text"].IsDummy ? "" : t["m_text"].AsString ?? "";
                    // letter spacing made for CJK spreads Thai into single letters; Latin decoration keeps it
                    bool csFix = !t["m_characterSpacing"].IsDummy && t["m_characterSpacing"].AsFloat > 2 && !(txt.Length > 0 && txt.All(ch => ch < 128));
                    if (csFix) t["m_characterSpacing"].AsFloat = 0f;
                    if (prefab.TruncOff && !t["m_overflowMode"].IsDummy && t["m_overflowMode"].AsInt == 3) { t["m_overflowMode"].AsInt = 0; csFix = true; }
                    bool wraps = (!t["m_enableWordWrapping"].IsDummy && t["m_enableWordWrapping"].AsBool) ||
                                 (!t["m_TextWrappingMode"].IsDummy && t["m_TextWrappingMode"].AsInt == 1);
                    long gid = t["m_GameObject"].IsDummy ? 0 : t["m_GameObject"]["m_PathID"].AsLong;
                    if (t["m_enableAutoSizing"].AsBool || (wraps && heightDriven.Contains(gid)))
                    {
                        if (csFix) { newData[i.PathId] = t; changed++; }
                        continue;
                    }
                    float fs = t["m_fontSize"].AsFloat;
                    t["m_enableAutoSizing"].AsBool = true;
                    t["m_fontSizeMax"].AsFloat = fs;
                    t["m_fontSizeMin"].AsFloat = (float)Math.Max(8.0, Math.Round(fs * rules.AutosizeMin, MidpointRounding.ToEven));
                    newData[i.PathId] = t; changed++;
                }
            }

            if (changed == 0) return (Array.Empty<byte>(), 0, missing);
            foreach (var (pid, f) in newData) byId[pid].SetNewData(f);
            bun.file.BlockAndDirInfo.DirectoryInfos[dirIndex].SetNewData(inst.file);
            var raw = new MemoryStream();
            using (var w = new AssetsFileWriter(raw)) bun.file.Write(w);
            var unpacked = new AssetBundleFile();
            unpacked.Read(new AssetsFileReader(new MemoryStream(raw.ToArray())));
            var packed = new MemoryStream();
            using (var w = new AssetsFileWriter(packed)) unpacked.Pack(w, AssetBundleCompressionType.LZ4);
            return (packed.ToArray(), changed, missing);
        }
        finally { am.UnloadAll(true); }
    }
}
