using System.Buffers.Binary;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace AzurPromiliaThaiPatcher;

public sealed class EmbeddedPayloadEntry
{
    [JsonPropertyName("rel_path")] public string RelPath { get; set; } = "";
    [JsonPropertyName("mode")] public string Mode { get; set; } = "full";
    [JsonPropertyName("mod_size")] public long ModSize { get; set; }
    [JsonPropertyName("mod_sha256")] public string ModSha256 { get; set; } = "";
    [JsonPropertyName("jp_sha256")] public string? JpSha256 { get; set; }
    [JsonPropertyName("jp_pad_b64")] public string? JpPadB64 { get; set; }
    [JsonPropertyName("th_pad_b64")] public string? ThPadB64 { get; set; }
    [JsonPropertyName("payload_offset")] public long PayloadOffset { get; set; }
    [JsonPropertyName("payload_len")] public int PayloadLen { get; set; }
    /// <summary>Split packs: the file is these slices decompressed and joined in order (qdfevq: the base pack's JP part
    /// with the fonts, the text pack's static text, the base pack's camera trigger + legacy font).</summary>
    [JsonPropertyName("parts")] public List<PayloadPart>? Parts { get; set; }
    // Thai strings by JP text, for a string pool that CPDD's optional mods rewrote (see RemapVstring)
    [JsonPropertyName("vstring_map_offset")] public long VstringMapOffset { get; set; }
    [JsonPropertyName("vstring_map_len")] public int VstringMapLen { get; set; }
    [JsonPropertyName("vstring_map_count")] public int VstringMapCount { get; set; }
    [JsonPropertyName("vstring_header_sha256")] public string? VstringHeaderSha256 { get; set; }
    [JsonPropertyName("vstring_manifest_rel")] public string? VstringManifestRel { get; set; }
    [JsonPropertyName("vstring_manifest_size_at")] public List<int>? VstringManifestSizeAt { get; set; }
    [JsonPropertyName("vstring_manifest_crc_at")] public List<int>? VstringManifestCrcAt { get; set; }
    [JsonPropertyName("camera_mod_fix")] public CameraModFix? CameraModFix { get; set; }
    [JsonPropertyName("append_base_len")] public long AppendBaseLen { get; set; }
    [JsonPropertyName("append_base_sha256")] public string? AppendBaseSha256 { get; set; }
    [JsonPropertyName("h3y_offset_fields")] public List<int>? H3yOffsetFields { get; set; }
    [JsonPropertyName("h3y_file_pos")] public int H3yFilePos { get; set; }
    // default manifest by key (payloads from 2026-12-21): each entry found by its JP size+CRC, not a fixed position
    [JsonPropertyName("blobs")] public List<ManifestBlob>? Blobs { get; set; }
    [JsonPropertyName("h3y_index")] public int H3yIndex { get; set; }
}

/// <summary>One sub-bundle the Thai patch serves from the tail of qdfevq: the 12-byte manifest key (size q + CRC u32)
/// of the game's own sub-bundle, the key of ours, and where ours sits after the end of the JP qdfevq.</summary>
public sealed class ManifestBlob
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("jp")] public string Jp { get; set; } = "";
    [JsonPropertyName("new")] public string New { get; set; } = "";
    [JsonPropertyName("tail")] public long Tail { get; set; }
    [JsonPropertyName("from")] public int From { get; set; }
}

/// <summary>Where the Thai patch's own copy of pre_worldVirtualCamera keeps the floats CPDD's camera mods edit.</summary>
public sealed class CameraModFix
{
    [JsonPropertyName("asset")] public string Asset { get; set; } = "";
    [JsonPropertyName("manifest_entry_pos")] public int ManifestEntryPos { get; set; }
    [JsonPropertyName("manifest_file_pos")] public int ManifestFilePos { get; set; }
    [JsonPropertyName("blob_offset")] public long BlobOffset { get; set; }
    [JsonPropertyName("blob_len")] public int BlobLen { get; set; }
    [JsonPropertyName("fields")] public List<CameraModField> Fields { get; set; } = new();
}

public sealed class PayloadPart
{
    [JsonPropertyName("offset")] public long Offset { get; set; }
    [JsonPropertyName("len")] public int Len { get; set; }
}

public sealed class CameraModField
{
    [JsonPropertyName("key")] public string Key { get; set; } = "";
    [JsonPropertyName("jp")] public double Jp { get; set; }
    [JsonPropertyName("at")] public long At { get; set; }
}

public sealed class EmbeddedPayloadHeader
{
    [JsonPropertyName("build_label")] public string BuildLabel { get; set; } = "";
    [JsonPropertyName("payload_id")] public string PayloadId { get; set; } = "";
    [JsonPropertyName("built_at")] public string BuiltAt { get; set; } = "";
    [JsonPropertyName("game_build")] public string GameBuild { get; set; } = "";
    [JsonPropertyName("entries")] public List<EmbeddedPayloadEntry> Entries { get; set; } = new();
    /// <summary>Local Wiki (story_reader.html) packed outside the game entries; null in older payloads.</summary>
    [JsonPropertyName("wiki")] public EmbeddedWikiBlob? Wiki { get; set; }
    /// <summary>layout_rules.json as built with this payload (payloads from 2026-12-22); the app edits the layout
    /// prefabs in the player's own game with it. Null in older payloads (their layout bundles are in qdfevq).</summary>
    [JsonPropertyName("layout")] public EmbeddedLayoutBlob? Layout { get; set; }
    /// <summary>Split packs only: the Thai news catalog (the app's own copy is the fallback).</summary>
    [JsonPropertyName("news")] public EmbeddedLayoutBlob? News { get; set; }
    /// <summary>Split packs only (ThaiTextPack.bin): the ThaiFontsBase.bin this text pack was built on.</summary>
    [JsonPropertyName("base")] public PackBaseRef? Base { get; set; }
    [JsonPropertyName("min_patcher")] public string? MinPatcher { get; set; }
}

public sealed class EmbeddedLayoutBlob
{
    [JsonPropertyName("payload_offset")] public long PayloadOffset { get; set; }
    [JsonPropertyName("payload_len")] public int PayloadLen { get; set; }
    [JsonPropertyName("size")] public long Size { get; set; }
    [JsonPropertyName("sha256")] public string Sha256 { get; set; } = "";
    [JsonPropertyName("version")] public string Version { get; set; } = "";
    [JsonPropertyName("format")] public int Format { get; set; }
}

public sealed class EmbeddedWikiBlob
{
    [JsonPropertyName("format")] public string Format { get; set; } = "";
    [JsonPropertyName("payload_offset")] public long PayloadOffset { get; set; }
    [JsonPropertyName("payload_len")] public int PayloadLen { get; set; }
    [JsonPropertyName("size")] public long Size { get; set; }
    [JsonPropertyName("sha256")] public string Sha256 { get; set; } = "";
    /// <summary>Split packs: the zip is a file of its own (ThaiWikiPack.zip), fetched when the Wiki is opened.</summary>
    [JsonPropertyName("file")] public string? File { get; set; }
}

public sealed class AppConfig
{
    [JsonPropertyName("config_version")] public int ConfigVersion { get; set; } = 0;
    [JsonPropertyName("game_root")] public string GameRoot { get; set; } = "";
    [JsonPropertyName("thai_mod_root")] public string ThaiModRoot { get; set; } = "";
    [JsonPropertyName("cpdd_exe")] public string CpddExe { get; set; } = "";
    [JsonPropertyName("launcher_exe")] public string LauncherExe { get; set; } = "";
}

public sealed class PatchedFileRecord
{
    [JsonPropertyName("rel_path")] public string RelPath { get; set; } = "";
    [JsonPropertyName("existed_before")] public bool ExistedBefore { get; set; }
    [JsonPropertyName("backup_sha256")] public string BackupSha256 { get; set; } = "";
    [JsonPropertyName("backup_size")] public long BackupSize { get; set; }
    [JsonPropertyName("mod_sha256")] public string ModSha256 { get; set; } = "";
    [JsonPropertyName("mod_size")] public long ModSize { get; set; }
}

public sealed class PatchState
{
    [JsonPropertyName("schema")] public int Schema { get; set; } = 1;
    [JsonPropertyName("applied")] public bool Applied { get; set; }
    [JsonPropertyName("applied_at")] public string AppliedAt { get; set; } = "";
    [JsonPropertyName("restored_at")] public string? RestoredAt { get; set; }
    [JsonPropertyName("game_root")] public string GameRoot { get; set; } = "";
    [JsonPropertyName("mod_source")] public string ModSource { get; set; } = "";
    [JsonPropertyName("payload_id")] public string? PayloadId { get; set; }
    [JsonPropertyName("payload_label")] public string? PayloadLabel { get; set; }
    [JsonPropertyName("files")] public List<PatchedFileRecord> Files { get; set; } = new();
    [JsonPropertyName("created_dirs")] public List<string> CreatedDirs { get; set; } = new();
}

public sealed class PatchJournal
{
    [JsonPropertyName("active")] public bool Active { get; set; }
    [JsonPropertyName("started_at")] public string StartedAt { get; set; } = "";
    [JsonPropertyName("game_root")] public string GameRoot { get; set; } = "";
    [JsonPropertyName("files")] public List<PatchedFileRecord> Files { get; set; } = new();
    [JsonPropertyName("created_dirs")] public List<string> CreatedDirs { get; set; } = new();
}

public sealed class BootConfigBackupState
{
    [JsonPropertyName("game_root")] public string GameRoot { get; set; } = "";
    [JsonPropertyName("backup_sha256")] public string BackupSha256 { get; set; } = "";
}

public sealed class TaaBackupState
{
    [JsonPropertyName("values")] public Dictionary<string, string> ValuesB64 { get; set; } = new();
}

public sealed class NewsReplacement
{
    [JsonPropertyName("start")] public int Start { get; set; }
    [JsonPropertyName("end")] public int End { get; set; }
    [JsonPropertyName("sha256")] public string Sha256 { get; set; } = "";
    [JsonPropertyName("th")] public string Th { get; set; } = "";
}

public sealed class NewsArticleSpec
{
    [JsonPropertyName("url")] public string Url { get; set; } = "";
    [JsonPropertyName("source_sha256")] public string SourceSha256 { get; set; } = "";
    [JsonPropertyName("source_size")] public int SourceSize { get; set; }
    [JsonPropertyName("replacements")] public List<NewsReplacement> Replacements { get; set; } = new();
}

public sealed class NewsThaiCatalog
{
    [JsonPropertyName("schema")] public int Schema { get; set; } = 1;
    [JsonPropertyName("articles")] public List<NewsArticleSpec> Articles { get; set; } = new();
}

public sealed class NewsPatchState
{
    [JsonPropertyName("applied")] public bool Applied { get; set; }
    [JsonPropertyName("patched_count")] public int PatchedCount { get; set; }
    [JsonPropertyName("files")] public Dictionary<string, string> BackupShaByPath { get; set; } = new();
    /// <summary>sha256 of each cache file as this app wrote it; a different sha means the game has replaced the file since.</summary>
    [JsonPropertyName("patched")] public Dictionary<string, string> PatchedShaByPath { get; set; } = new();
}

public sealed class CpddStatus
{
    public bool Found { get; set; }
    public string Status { get; set; } = "unknown";
    public bool Active { get; set; }
    public bool EnglishInstalled { get; set; }
    /// <summary>Full paths of files listed in CPDD's gameplay-installed.json that currently hold CPDD's patched bytes
    /// (filled only when asked for, since it hashes files).</summary>
    public List<string> ModifiedFiles { get; set; } = new();
}

public enum LangStatusCode
{
    InvalidGame,
    Japanese,
    Thai,
    ThaiModified,
    EnglishCpdd,
    Conflict,
    Interrupted
}

public sealed class LangStatusResult
{
    public LangStatusCode Code { get; set; }
    public string Title { get; set; } = "";
    public string BuildSummary { get; set; } = "";
    public string Detail { get; set; } = "";
    public bool HasBackup { get; set; }
    public int ModFileCount { get; set; }
    public string ModBuildLabel { get; set; } = "";
    public List<string> BuildWarnings { get; set; } = new();
    public CpddStatus Cpdd { get; set; } = new();
    public bool HasInterruptedPatch { get; set; }
    /// <summary>Thai is installed from an older ThaiPatchPayload.bin than the one next to the app.</summary>
    public bool PayloadOutdated { get; set; }
    /// <summary>Changes left by older patcher builds that shipped optional mods (boot.config, TAA, CPDD font-only).</summary>
    public List<string> LegacyLeftovers { get; set; } = new();
    public bool ThaiNewsApplied { get; set; }
    public int ThaiNewsCount { get; set; }
}

public sealed class PatchEngine
{
    public const string EmbeddedSourceToken = "@embedded";
    private const string EmbeddedResourceName = "ThaiPatchPayload.bin";
    private const string NewsCatalogResourceName = "NewsThaiCatalog.json";
    private const string HotfixDllResourceName = "HotfixFullText.dll";
    private const string HotfixManifestResourceName = "HotfixFullText.xml";
    private const string HotfixGameAssemblySha256 = "b5af96a0df164e246c9c5c89dd8b83ce7359f32d2a390e61681629a0f0eb244f";

    public string AppDataDir { get; }
    public string BackupDir { get; }
    public string ExtractDir { get; }
    public string ConfigPath { get; }
    public string StatePath { get; }
    public string FontOnlyStatePath { get; }
    public string JournalPath { get; }
    public string BootBackupStatePath { get; }
    public string TaaBackupStatePath { get; }
    public string NewsStatePath { get; }
    public string CpddAppData { get; }

    public static string CachedPayloadPath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AzurPromiliaThaiPatcher", EmbeddedResourceName);

    public static string? FindExternalPayloadPath()
    {
        var baseDir = AppContext.BaseDirectory;
        string[] candidates =
        {
            Path.Combine(baseDir, EmbeddedResourceName),
            CachedPayloadPath,
            Path.Combine(baseDir, "Assets", EmbeddedResourceName),
            Path.GetFullPath(Path.Combine(baseDir, "..", "Assets", EmbeddedResourceName)),
        };
        return candidates.FirstOrDefault(File.Exists);
    }

    private static Stream? OpenPayloadStream()
    {
        var split = ThaiPacks.OpenSplit();
        if (split != null) return split;
        var ext = FindExternalPayloadPath();
        if (ext != null) return File.OpenRead(ext);
        return Assembly.GetExecutingAssembly().GetManifestResourceStream(EmbeddedResourceName);
    }

    public static bool IsPayloadAvailableLocally =>
        ThaiPacks.SplitAvailable || FindExternalPayloadPath() != null ||
        Assembly.GetExecutingAssembly().GetManifestResourceInfo(EmbeddedResourceName) != null;

    public static bool HasEmbeddedPayload => true;

    public static bool IsEmbeddedSource(string? modRoot) =>
        HasEmbeddedPayload &&
        (string.IsNullOrWhiteSpace(modRoot) ||
         string.Equals(modRoot.Trim(), EmbeddedSourceToken, StringComparison.OrdinalIgnoreCase));

    private static (EmbeddedPayloadHeader Header, long DataStartOffset) ReadEmbeddedHeader(Stream s)
    {
        if (s is SplitPayloadStream sp) return (sp.Header, 0);
        var magic = new byte[8];
        s.ReadExactly(magic);
        if (Encoding.ASCII.GetString(magic) != "APTH0001")
            throw new InvalidDataException("Invalid embedded Thai patch payload header.");

        var lenBuf = new byte[4];
        s.ReadExactly(lenBuf);
        int hdrLen = BinaryPrimitives.ReadInt32LittleEndian(lenBuf);
        var hdrBytes = new byte[hdrLen];
        s.ReadExactly(hdrBytes);
        var header = JsonSerializer.Deserialize<EmbeddedPayloadHeader>(hdrBytes, JsonOpts)
                     ?? throw new InvalidDataException("Failed to deserialize embedded payload header.");
        return (header, 12L + hdrLen);
    }

    public static EmbeddedPayloadHeader? TryLoadEmbeddedHeader()
    {
        if (!HasEmbeddedPayload) return null;
        try
        {
            using var s = OpenPayloadStream();
            if (s == null) return null;
            return ReadEmbeddedHeader(s).Header;
        }
        catch { return null; }
    }

    private static void XorRPayloadInPlace(byte[] buf, byte[] pad)
    {
        const int startPos = 0x1018;
        if (buf.Length <= startPos) return;
        int pos = startPos;
        int idx = startPos;
        int n = buf.Length;
        while (idx < n)
        {
            int page = pos >> 12;
            int pOff = pos & 0xFFF;
            int take = Math.Min(4096 - pOff, n - idx);
            int shift = pad[page & 0xFF];
            int kStart = (shift + pOff) & 0xFFF;
            for (int i = 0; i < take; i++)
            {
                buf[idx + i] ^= pad[(kStart + i) & 0xFFF];
            }
            idx += take;
            pos += take;
        }
    }

    /// <summary>Our part of qdfevq (everything after the JP file) appended to another version of that file.</summary>
    internal static byte[] AppendOntoBase(byte[] ours, byte[] baseBytes, long jpLen, out long shift)
    {
        shift = baseBytes.LongLength - jpLen;
        var merged = new byte[baseBytes.LongLength + ours.LongLength - jpLen];
        Buffer.BlockCopy(baseBytes, 0, merged, 0, baseBytes.Length);
        Buffer.BlockCopy(ours, (int)jpLen, merged, baseBytes.Length, (int)(ours.LongLength - jpLen));
        return merged;
    }

    /// <summary>After our manifest patch: move our blob offsets when they sit after CPDD's version of qdfevq, set that
    /// file's size and CRC, and the camera sub-bundle's CRC when CPDD's camera mods were applied to our copy.</summary>
    internal static void FixDefaultManifest(byte[] mfb, EmbeddedPayloadEntry entry,
        (long Shift, long Size, uint Crc)? h3yMerge, (CameraModFix Fix, uint BlobCrc, uint FileCrc)? cameraFix)
    {
        if (h3yMerge is { } hm)
        {
            if (hm.Shift != 0 && entry.H3yOffsetFields != null)
                foreach (var pos in entry.H3yOffsetFields)
                    BitConverter.TryWriteBytes(mfb.AsSpan(pos + 4, 8), BitConverter.ToInt64(mfb, pos + 4) + hm.Shift);
            if (entry.H3yFilePos > 0)
            {
                BitConverter.TryWriteBytes(mfb.AsSpan(entry.H3yFilePos, 8), hm.Size);
                BitConverter.TryWriteBytes(mfb.AsSpan(entry.H3yFilePos + 12, 4), hm.Crc);
            }
        }
        if (cameraFix is { } cf)
        {
            BitConverter.TryWriteBytes(mfb.AsSpan(cf.Fix.ManifestEntryPos + 8, 4), cf.BlobCrc);
            if (h3yMerge == null) BitConverter.TryWriteBytes(mfb.AsSpan(cf.Fix.ManifestFilePos + 12, 4), cf.FileCrc);
        }
    }

    /// <summary>Test hook: builds qdfevq and the default manifest the way install would on top of the game's current
    /// (CPDD-modded) files, into outDir. Reads the game and CPDD's data only.</summary>
    public string DefaultPackageMergeForTest(string gameDir, string outDir)
    {
        using var resStream = OpenPayloadStream() ?? throw new InvalidOperationException("Missing ThaiPatchPayload.bin");
        var (header, dataStart) = ReadEmbeddedHeader(resStream);
        var h = header.Entries.First(e => e.AppendBaseLen > 0);
        var m = header.Entries.First(e => e.Mode == "manifest_patch");
        var log = new StringBuilder();
        var ours = EntryBytes(resStream, dataStart, h);
        var baseH = File.ReadAllBytes(Path.Combine(gameDir, h.RelPath));
        long shift = 0;
        bool cpddBase = !string.Equals(Convert.ToHexString(SHA256.HashData(baseH)), h.AppendBaseSha256, StringComparison.OrdinalIgnoreCase);
        var outH = cpddBase ? AppendOntoBase(ours, baseH, h.AppendBaseLen, out shift) : ours;
        var hPath = Path.Combine(outDir, Path.GetFileName(h.RelPath));
        File.WriteAllBytes(hPath, outH);
        (CameraModFix, uint, uint)? cam = null;
        if (h.CameraModFix != null && ApplyCpddCameraMods(hPath, h.CameraModFix, l => log.AppendLine(l), shift) is { } c)
            cam = (h.CameraModFix, c.BlobCrc, c.FileCrc);
        var finalH = File.ReadAllBytes(hPath);
        (long, long, uint)? merge = cpddBase || cam != null ? (shift, finalH.LongLength, Crc32(finalH)) : null;
        var mfb = File.ReadAllBytes(Path.Combine(gameDir, m.RelPath));
        using (var pdoc = JsonDocument.Parse(DecompressBrotliSlice(resStream, dataStart + m.PayloadOffset, m.PayloadLen)))
            foreach (var item in pdoc.RootElement.EnumerateArray())
            {
                var d = Convert.FromBase64String(item[1].GetString()!);
                Buffer.BlockCopy(d, 0, mfb, item[0].GetInt32(), d.Length);
            }
        FixDefaultManifest(mfb, m, merge, cam);
        File.WriteAllBytes(Path.Combine(outDir, Path.GetFileName(m.RelPath)), mfb);
        return $"{log}cpdd_base={cpddBase} shift={shift} h3y_len={finalH.LongLength} h3y_crc={Crc32(finalH):x8} jp_len={h.AppendBaseLen} file_pos={m.H3yFilePos} fields={m.H3yOffsetFields?.Count}";
    }

    /// <summary>True when this game file is a version CPDD made: CPDD's install record lists it as its patched file, or
    /// CPDD's recovery store (read-only, files named by SHA-256) holds a copy with the same hash. The second case covers
    /// files CPDD left changed after removing its mods and dropping them from its record.</summary>
    private bool IsCpddVersion(string gameDir, string path)
    {
        if (GetCpddStatus(gameDir, checkFiles: true).ModifiedFiles.Contains(NormPath(path), StringComparer.OrdinalIgnoreCase))
            return true;
        try
        {
            if (!Directory.Exists(CpddAppData) || !File.Exists(path)) return false;
            var name = CachedSha256(path) + ".asset";
            foreach (var dir in Directory.GetDirectories(CpddAppData))
            {
                var f = Path.Combine(dir, name);
                if (File.Exists(f) && new FileInfo(f).Length == new FileInfo(path).Length) return true;
            }
        }
        catch { }
        return false;
    }

    private string? CpddMappingPath()
    {
        try
        {
            foreach (var file in Directory.GetFiles(CpddAppData, "gameplay-installed.json", SearchOption.AllDirectories))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(file));
                if (doc.RootElement.TryGetProperty("catalog_path", out var cp) && cp.GetString() is { } c)
                {
                    var m = Path.Combine(Path.GetDirectoryName(c)!, "mapping.json");
                    if (File.Exists(m)) return m;
                }
            }
            var rel = Path.Combine(CpddAppData, "updates", "releases");
            return Directory.Exists(rel)
                ? Directory.GetFiles(rel, "mapping.json", SearchOption.AllDirectories).OrderByDescending(File.GetLastWriteTimeUtc).FirstOrDefault()
                : null;
        }
        catch { return null; }
    }

    /// <summary>The Thai patch serves its own copy of pre_worldVirtualCamera (it carries the hotfix trigger), so
    /// CPDD's camera mods on the game's copy would stop working while Thai is installed. When those CPDD mods are on,
    /// write CPDD's values (read from CPDD's own mapping.json) into our copy. Returns the new CRCs for the manifest.</summary>
    private (uint BlobCrc, uint FileCrc)? ApplyCpddCameraMods(string h3yPath, CameraModFix fix, Action<string> onLog, long shift = 0)
    {
        var features = new[] { "no_camera_fade", "disable_camera_smoothing" }.Where(CpddModOn).ToHashSet();
        var zoomFov = CpddModOption("zoom_fov") is { ValueKind: JsonValueKind.Object } z &&
                      z.TryGetProperty("zoom_tenths", out var zt) && z.TryGetProperty("fov", out var fv) &&
                      zt.TryGetDouble(out var zoomTenths) && fv.TryGetDouble(out var fov)
            ? (Zoom: (float)(zoomTenths / 10.0), Fov: (float)fov) : ((float Zoom, float Fov)?)null;
        if (features.Count == 0 && zoomFov == null) return null;
        var mapping = features.Count > 0 ? CpddMappingPath() : null;
        if (features.Count > 0 && mapping == null)
            onLog("ม็อดกล้องของ CPDD เปิดอยู่ แต่ไม่พบ mapping.json ของ CPDD — ข้ามค่ากล้องจาก mapping");

        var byKey = fix.Fields.ToDictionary(f => f.Key, StringComparer.Ordinal);
        var bytes = File.ReadAllBytes(h3yPath);
        int set = 0, skipped = 0;
        if (zoomFov is { } zf)
        {
            // CPDD "Zoom and FOV": the field of view and both follow-distance limits take the player's values
            foreach (var (key, val) in new[] { ("-8142963162657574775:m_Lens.FieldOfView", zf.Fov),
                                               ("-3136739870792535927:distanceMax", zf.Zoom),
                                               ("-1569030811872907127:m_CameraDistance", zf.Zoom) })
            {
                if (!byKey.TryGetValue(key, out var ours) || BitConverter.ToSingle(bytes, (int)(ours.At + shift)) != (float)ours.Jp) { skipped++; continue; }
                BitConverter.TryWriteBytes(bytes.AsSpan((int)(ours.At + shift), 4), val);
                set++;
            }
            features.Add("zoom_fov");
        }
        if (mapping != null)
        using (var doc = JsonDocument.Parse(File.ReadAllText(mapping)))
        {
            foreach (var m in doc.RootElement.GetProperty("optional_mods").EnumerateArray())
            {
                if (!string.Equals(m.GetProperty("asset").GetString(), fix.Asset, StringComparison.OrdinalIgnoreCase)) continue;
                if (m.GetProperty("scope").GetString() != "current" || !features.Contains(m.GetProperty("feature").GetString() ?? "")) continue;
                foreach (var o in m.GetProperty("objects").EnumerateArray())
                {
                    long pid = o.GetProperty("path_id").GetInt64();
                    foreach (var f in o.GetProperty("fields").EnumerateArray())
                    {
                        if (f.GetProperty("kind").GetString() != "float") { skipped++; continue; }
                        var key = $"{pid}:{f.GetProperty("path").GetString()}";
                        float before = (float)f.GetProperty("before").GetDouble(), after = (float)f.GetProperty("after").GetDouble();
                        if (!byKey.TryGetValue(key, out var ours) || (float)ours.Jp != before ||
                            BitConverter.ToSingle(bytes, (int)(ours.At + shift)) != before) { skipped++; continue; }
                        BitConverter.TryWriteBytes(bytes.AsSpan((int)(ours.At + shift), 4), after);
                        set++;
                    }
                }
            }
        }
        if (set == 0) return null;
        File.WriteAllBytes(h3yPath, bytes);
        onLog($"ม็อดกล้องของ CPDD ({string.Join(", ", features)}) ใช้กับกล้องในแพตช์ไทยแล้ว ({set} ค่า{(skipped > 0 ? $", ข้าม {skipped}" : "")})");
        return (Crc32(bytes.AsSpan((int)(fix.BlobOffset + shift), fix.BlobLen).ToArray()), Crc32(bytes));
    }

    private static byte[] WritePoolEntry(byte[] mfBytes, List<int> sizeAt, List<int> crcAt, long size, uint crc)
    {
        foreach (var at in sizeAt) BitConverter.TryWriteBytes(mfBytes.AsSpan(at, 8), size);
        foreach (var at in crcAt) BitConverter.TryWriteBytes(mfBytes.AsSpan(at, 4), crc);
        return mfBytes;
    }

    /// <summary>True when the manifest holds exactly this pool's size and CRC at every listed position,
    /// i.e. its layout is the one the payload was built from.</summary>
    private static bool ManifestListsPool(string manifestPath, List<int> sizeAt, List<int> crcAt, long size, uint crc)
    {
        var b = File.ReadAllBytes(manifestPath);
        foreach (var at in sizeAt)
            if (at < 0 || at + 8 > b.Length || BitConverter.ToInt64(b, at) != size) return false;
        foreach (var at in crcAt)
            if (at < 0 || at + 4 > b.Length || BitConverter.ToUInt32(b, at) != crc) return false;
        return sizeAt.Count > 0 && crcAt.Count > 0;
    }

    // ---- install on a game build newer than the payload (2026-12-21) ----
    // A game update renames the manifests (0release_<package>_<build>), may rename the string pool, and shifts every
    // entry in the manifests. The payload carries keys instead of positions: the pool is found by its JP header and
    // rebuilt from the JP-to-Thai map, and each default-manifest entry by the size+CRC of the game's own sub-bundle.
    // Entries whose sub-bundle the update changed are left to the game (those screens show the game's own layout
    // until a new payload is built).

    private static readonly Regex ManifestFileName = new(@"^0release_(.+)_(\d+)\.(bytes|hash)$", RegexOptions.IgnoreCase);

    /// <summary>The game's current manifest for this package: the highest build number in that folder (the game
    /// leaves older manifests behind after an update). Other paths come back unchanged.</summary>
    internal static string ResolveManifestRel(string gameDir, string rel)
    {
        var m = ManifestFileName.Match(Path.GetFileName(rel));
        if (!m.Success) return rel;
        var dirRel = Path.GetDirectoryName(rel) ?? "";
        var dir = Path.Combine(gameDir, dirRel);
        if (!Directory.Exists(dir)) return rel;
        var pkg = m.Groups[1].Value;
        long best = -1;
        foreach (var f in Directory.GetFiles(dir, $"0release_{pkg}_*.bytes"))
        {
            var mm = ManifestFileName.Match(Path.GetFileName(f));
            if (mm.Success && mm.Groups[1].Value.Equals(pkg, StringComparison.OrdinalIgnoreCase) &&
                long.TryParse(mm.Groups[2].Value, out var n) && n > best)
                best = n;
        }
        return best < 0 ? rel : Path.Combine(dirRel, $"0release_{pkg}_{best}.{m.Groups[3].Value}");
    }

    /// <summary>True when the default manifest lists this file (file entry: size q at +0, CRC u32 at +12).</summary>
    internal static bool ManifestListsFile(string manifestPath, string filePath)
    {
        if (!File.Exists(manifestPath) || !File.Exists(filePath)) return false;
        var mf = File.ReadAllBytes(manifestPath);
        long size = new FileInfo(filePath).Length;
        uint crc = Crc32(File.ReadAllBytes(filePath));
        return FindAll(mf, BitConverter.GetBytes(size)).Any(i => i + 16 <= mf.Length && BitConverter.ToUInt32(mf, i + 12) == crc);
    }

    internal static List<int> FindAll(byte[] hay, ReadOnlySpan<byte> needle)
    {
        var hits = new List<int>();
        int from = 0;
        while (from <= hay.Length - needle.Length)
        {
            int i = hay.AsSpan(from).IndexOf(needle);
            if (i < 0) break;
            hits.Add(from + i);
            from += i + 1;
        }
        return hits;
    }

    /// <summary>The game's current string pool: a raw_base file with the JP pool header (so the same XOR pad) whose
    /// size and CRC the game's raw_base manifest lists. An older pool left on disk is not listed, so it is skipped.</summary>
    internal static string? FindPoolRel(string gameDir, string poolRel, string rbManifestRel, string headerSha)
    {
        var mfPath = Path.Combine(gameDir, rbManifestRel);
        var dir = Path.Combine(gameDir, Path.GetDirectoryName(poolRel) ?? "");
        if (!File.Exists(mfPath) || !Directory.Exists(dir)) return null;
        var mf = File.ReadAllBytes(mfPath);
        var names = new List<string> { Path.GetFileName(poolRel) };
        names.AddRange(Directory.GetFiles(dir, "*.r").Select(Path.GetFileName)!);
        foreach (var name in names.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var p = Path.Combine(dir, name);
            if (!File.Exists(p)) continue;
            long size = new FileInfo(p).Length;
            if (size < 0x1018 || FindAll(mf, BitConverter.GetBytes(size)).Count == 0) continue;
            var head = new byte[0x1018];
            using (var fs = File.OpenRead(p)) fs.ReadExactly(head);
            if (!string.Equals(Convert.ToHexString(SHA256.HashData(head)), headerSha, StringComparison.OrdinalIgnoreCase)) continue;
            if (FindAll(mf, BitConverter.GetBytes(Crc32(File.ReadAllBytes(p)))).Count == 0) continue;
            return Path.Combine(Path.GetDirectoryName(poolRel) ?? "", name);
        }
        return null;
    }

    /// <summary>The bundle file our fonts and static text are appended to, in this game. A game update can rebuild it
    /// under a new name (qdfevq… became tn6gmj… on build 36073714) with nearly all of its sub-bundles unchanged, so when
    /// the name is gone the file is found by content: the manifest says which container now holds those sub-bundles and
    /// at which offsets, and the game file with the same bytes there, listed in the manifest, is the one.</summary>
    internal static string? FindAppendTargetRel(string gameDir, string rel, string dfManifestRel, Func<byte[]> jpFile)
    {
        var mfPath = Path.Combine(gameDir, dfManifestRel);
        if (!File.Exists(mfPath)) return null;
        if (ManifestListsFile(mfPath, Path.Combine(gameDir, rel))) return rel;
        var mf = File.ReadAllBytes(mfPath);
        var votes = new Dictionary<uint, List<(long Offset, long Size, uint Crc)>>();
        foreach (var (at, size) in SubBundles(jpFile()))
        {
            if (votes.Values.Any(v => v.Count >= 8)) break;
            foreach (var hit in FindAll(mf, at.Key))
                if (hit + 44 <= mf.Length)
                {
                    var ix = BitConverter.ToUInt32(mf, hit + 32);
                    if (!votes.TryGetValue(ix, out var l)) votes[ix] = l = new();
                    l.Add((BitConverter.ToInt64(mf, hit + 36), size, at.Crc));
                }
        }
        if (votes.Count == 0) return null;
        var want = votes.Values.OrderByDescending(v => v.Count).First();
        if (want.Count < 3) return null;
        var dirRel = Path.GetDirectoryName(rel) ?? "";
        var dir = Path.Combine(gameDir, dirRel);
        if (!Directory.Exists(dir)) return null;
        long end = want.Max(w => w.Offset + w.Size);
        foreach (var p in Directory.GetFiles(dir, "*.r"))
        {
            if (new FileInfo(p).Length < end) continue;
            using (var fs = File.OpenRead(p))
            {
                bool same = true;
                foreach (var w in want)
                {
                    var buf = new byte[w.Size];
                    fs.Position = w.Offset;
                    fs.ReadExactly(buf, 0, 8);
                    if (!buf.AsSpan(0, 8).SequenceEqual("UnityFS\0"u8)) { same = false; break; }
                    fs.ReadExactly(buf, 8, buf.Length - 8);
                    if (Crc32(buf) != w.Crc) { same = false; break; }
                }
                if (!same) continue;
            }
            if (ManifestListsFile(mfPath, p)) return Path.Combine(dirRel, Path.GetFileName(p));
        }
        return null;
    }

    /// <summary>Every UnityFS sub-bundle in a bundle file: its manifest key (size q + CRC u32), CRC and size.</summary>
    private static IEnumerable<((byte[] Key, uint Crc) At, long Size)> SubBundles(byte[] file)
    {
        int p = 0;
        while (p < file.Length)
        {
            int i = file.AsSpan(p).IndexOf("UnityFS\0"u8);
            if (i < 0) yield break;
            p += i;
            long size = 0;
            int z1 = p + 12 < file.Length ? Array.IndexOf(file, (byte)0, p + 12) : -1;
            int z2 = z1 >= 0 && z1 + 1 < file.Length ? Array.IndexOf(file, (byte)0, z1 + 1) : -1;
            if (z2 >= 0 && z2 + 9 <= file.Length) size = BinaryPrimitives.ReadInt64BigEndian(file.AsSpan(z2 + 1, 8));
            if (size <= 0 || p + size > file.Length) { p += 8; continue; }
            uint crc = Crc32(file.AsSpan(p, (int)size).ToArray());
            var key = new byte[12];
            BitConverter.TryWriteBytes(key.AsSpan(0, 8), size);
            BitConverter.TryWriteBytes(key.AsSpan(8, 4), crc);
            yield return ((key, crc), size);
            p += (int)size;
        }
    }

    /// <summary>Where the raw_base manifest lists this pool (size q, CRC u32), so the Thai pool's values can go there.</summary>
    internal static (List<int> SizeAt, List<int> CrcAt)? PoolPositions(byte[] rbManifest, long size, uint crc)
    {
        var sizeAt = FindAll(rbManifest, BitConverter.GetBytes(size));
        var crcAt = FindAll(rbManifest, BitConverter.GetBytes(crc));
        return sizeAt.Count > 0 && crcAt.Count > 0 ? (sizeAt, crcAt) : null;
    }

    /// <summary>Points the default manifest's entries at our sub-bundles in qdfevq, finding each entry by the game's
    /// own key. Entry layout: +0 size (q), +8 CRC (u32), +32 container file index (u32), +36 offset in that file (q).
    /// qdfevq's own file entry: size q at +0, CRC u32 at +12. baseLen/baseCrc describe the qdfevq the game had
    /// (our blobs start right after it); finalLen/finalCrc the file written. Returns the names left to the game.</summary>
    internal static List<string> PatchDefaultManifestByKey(byte[] mf, EmbeddedPayloadEntry entry,
        byte[] baseFile, long finalLen, uint finalCrc, uint? cameraBlobCrc,
        IReadOnlyList<(int Pos, byte[] JpKey, long Size, uint Crc, long Offset)>? live = null)
    {
        long baseLen = baseFile.LongLength;
        uint baseCrc = Crc32(baseFile);
        var found = new List<(ManifestBlob Blob, int Pos)>();
        var skipped = new List<string>();
        foreach (var b in entry.Blobs!)
        {
            var hits = FindAll(mf, Convert.FromBase64String(b.Jp));
            if (hits.Count == 1) found.Add((b, hits[0]));
            else skipped.Add(b.Name);
        }
        uint h3yIndex = ContainerIndexOf(mf, baseFile)
            ?? throw new InvalidOperationException("หาไฟล์ qdfevq ในตาราง manifest ของเกมไม่เจอ — แพตช์ไฟล์นี้ใช้กับเกมรุ่นนี้ไม่ได้ ต้องรอแพตช์รุ่นใหม่");
        var filePos = FindAll(mf, BitConverter.GetBytes(baseLen)).Where(i => i + 16 <= mf.Length && BitConverter.ToUInt32(mf, i + 12) == baseCrc).ToList();
        if (filePos.Count != 1)
            throw new InvalidOperationException("หารายการไฟล์ qdfevq ในตาราง manifest ของเกมไม่เจอ — แพตช์ไฟล์นี้ใช้กับเกมรุ่นนี้ไม่ได้ ต้องรอแพตช์รุ่นใหม่");
        foreach (var (b, pos) in found)
        {
            var key = Convert.FromBase64String(b.New);
            Buffer.BlockCopy(key, 0, mf, pos, key.Length);
            BitConverter.TryWriteBytes(mf.AsSpan(pos + 32, 4), h3yIndex);
            BitConverter.TryWriteBytes(mf.AsSpan(pos + 36, 8), baseLen + b.Tail);
            if (cameraBlobCrc is { } cc && b.Name == "world_camera_hotfix_trigger")
                BitConverter.TryWriteBytes(mf.AsSpan(pos + 8, 4), cc);
        }
        // the layout prefabs edited in this install (LayoutLive): their records, found in this same manifest
        foreach (var lv in live ?? Array.Empty<(int, byte[], long, uint, long)>())
        {
            if (!mf.AsSpan(lv.Pos, 12).SequenceEqual(lv.JpKey)) { skipped.Add($"layout record {lv.Pos}"); continue; }
            BitConverter.TryWriteBytes(mf.AsSpan(lv.Pos, 8), lv.Size);
            BitConverter.TryWriteBytes(mf.AsSpan(lv.Pos + 8, 4), lv.Crc);
            BitConverter.TryWriteBytes(mf.AsSpan(lv.Pos + 32, 4), h3yIndex);
            BitConverter.TryWriteBytes(mf.AsSpan(lv.Pos + 36, 8), lv.Offset);
        }
        BitConverter.TryWriteBytes(mf.AsSpan(filePos[0], 8), finalLen);
        BitConverter.TryWriteBytes(mf.AsSpan(filePos[0] + 12, 4), finalCrc);
        return skipped;
    }

    /// <summary>The manifest's container index of a bundle file: each UnityFS sub-bundle in the file is looked up by its
    /// size+CRC, and an entry counts only when its offset field (+36) is that sub-bundle's real position in the file;
    /// its container field (+32) is then the file's index. Any sub-bundle the game kept serves, not one chosen one.</summary>
    internal static uint? ContainerIndexOf(byte[] mf, byte[] file)
    {
        var sig = "UnityFS\0"u8;
        var votes = new Dictionary<uint, int>();
        int p = 0;
        while (p < file.Length && votes.Values.DefaultIfEmpty(0).Max() < 3)
        {
            int i = file.AsSpan(p).IndexOf(sig);
            if (i < 0) break;
            p += i;
            long size = 0;
            int q = p + 12;                                         // signature + format version (u32)
            int z1 = q < file.Length ? Array.IndexOf(file, (byte)0, q) : -1;
            int z2 = z1 >= 0 && z1 + 1 < file.Length ? Array.IndexOf(file, (byte)0, z1 + 1) : -1;
            if (z2 >= 0 && z2 + 9 <= file.Length)
                size = BinaryPrimitives.ReadInt64BigEndian(file.AsSpan(z2 + 1, 8));
            if (size <= 0 || p + size > file.Length) { p += sig.Length; continue; }
            var key = new byte[12];
            BitConverter.TryWriteBytes(key.AsSpan(0, 8), size);
            BitConverter.TryWriteBytes(key.AsSpan(8, 4), Crc32(file.AsSpan(p, (int)size).ToArray()));
            foreach (var at in FindAll(mf, key))
                if (at + 44 <= mf.Length && BitConverter.ToInt64(mf, at + 36) == p)
                {
                    var ix = BitConverter.ToUInt32(mf, at + 32);
                    votes[ix] = votes.GetValueOrDefault(ix) + 1;
                }
            p += (int)size;
        }
        if (votes.Count == 0) return null;
        var best = votes.OrderByDescending(v => v.Value).ToList();
        return best.Count == 1 || best[0].Value > best[1].Value ? best[0].Key : null;
    }

    /// <summary>Test hook: the four files a game update moves (string pool, raw_base manifest, qdfevq, default
    /// manifest), built the way install builds them from the game files in gameDir, written to outDir. Reads only.</summary>
    public string DynamicInstallForTest(string gameDir, string outDir)
    {
        using var res = OpenPayloadStream() ?? throw new InvalidOperationException("Missing ThaiPatchPayload.bin");
        var (header, dataStart) = ReadEmbeddedHeader(res);
        var sb = new StringBuilder();
        var pool = header.Entries.First(e => e.VstringMapLen > 0);
        var rbRel = ResolveManifestRel(gameDir, pool.VstringManifestRel!);
        var poolRel = FindPoolRel(gameDir, pool.RelPath, rbRel, pool.VstringHeaderSha256!) ?? throw new FileNotFoundException("pool not found");
        var src = File.ReadAllBytes(Path.Combine(gameDir, poolRel));
        byte[] th;
        if (string.Equals(Convert.ToHexString(SHA256.HashData(src)), pool.JpSha256, StringComparison.OrdinalIgnoreCase))
        { th = ApplyDeltaEntry(pool, src, res, dataStart); sb.AppendLine($"pool {poolRel}: delta"); }
        else
        {
            var map = ReadVstringMap(DecompressBrotliSlice(res, dataStart + pool.VstringMapOffset, pool.VstringMapLen));
            th = RemapVstring(src, Convert.FromBase64String(pool.JpPadB64!), map, out int n) ?? throw new InvalidDataException("pool layout");
            sb.AppendLine($"pool {poolRel}: remap {n}");
        }
        File.WriteAllBytes(Path.Combine(outDir, Path.GetFileName(poolRel)), th);
        var rbEntry = header.Entries.First(e => string.Equals(e.RelPath, pool.VstringManifestRel, StringComparison.OrdinalIgnoreCase));
        var rb = File.ReadAllBytes(Path.Combine(gameDir, rbRel));
        var pos = PoolPositions(rb, src.LongLength, Crc32(src)) ?? throw new InvalidDataException("pool not listed");
        if (string.Equals(Convert.ToHexString(SHA256.HashData(rb)), rbEntry.JpSha256, StringComparison.OrdinalIgnoreCase))
            rb = ApplyDeltaEntry(rbEntry, rb, res, dataStart);
        rb = WritePoolEntry(rb, pos.SizeAt, pos.CrcAt, th.LongLength, Crc32(th));
        File.WriteAllBytes(Path.Combine(outDir, Path.GetFileName(rbRel)), rb);
        sb.AppendLine($"raw_base manifest {rbRel}: size at {string.Join(",", pos.SizeAt)} crc at {string.Join(",", pos.CrcAt)}");

        var h = header.Entries.First(e => e.AppendBaseLen > 0);
        var ours = EntryBytes(res, dataStart, h);
        var m = header.Entries.First(e => e.Mode == "manifest_patch");
        var dfRel = ResolveManifestRel(gameDir, m.RelPath);
        var hRel = FindAppendTargetRel(gameDir, h.RelPath, dfRel, () => ours.AsSpan(0, (int)h.AppendBaseLen).ToArray()) ?? h.RelPath;
        sb.AppendLine($"font/static file {h.RelPath} -> {hRel}");
        var baseH = File.ReadAllBytes(Path.Combine(gameDir, hRel));
        bool jpBase = string.Equals(Convert.ToHexString(SHA256.HashData(baseH)), h.AppendBaseSha256, StringComparison.OrdinalIgnoreCase);
        var outH = jpBase ? ours : AppendOntoBase(ours, baseH, h.AppendBaseLen, out _);
        File.WriteAllBytes(Path.Combine(outDir, Path.GetFileName(hRel)), outH);
        var mfb = File.ReadAllBytes(Path.Combine(gameDir, dfRel));
        var skipped = PatchDefaultManifestByKey(mfb, m, baseH, outH.LongLength, Crc32(outH), null);
        sb.AppendLine($"qdfevq container index {ContainerIndexOf(File.ReadAllBytes(Path.Combine(gameDir, dfRel)), baseH)} (payload built with {m.H3yIndex})");
        File.WriteAllBytes(Path.Combine(outDir, Path.GetFileName(dfRel)), mfb);
        sb.AppendLine($"default manifest {dfRel}: applied {m.Blobs!.Count - skipped.Count}/{m.Blobs.Count}, jp_base={jpBase}");
        foreach (var n in skipped) sb.AppendLine($"  left to the game: {n}");
        return sb.ToString();
    }

    private static byte[] ApplyDeltaEntry(EmbeddedPayloadEntry entry, byte[] jpBytes, Stream res, long dataStart)
    {
        if (entry.PayloadLen == 0 && entry.VstringMapLen > 0)
        {
            // split packs carry no byte delta for the string pool: the JP->Thai map rebuilds it (same bytes, checked
            // against mod_sha256 by the caller)
            var map = ReadVstringMap(DecompressBrotliSlice(res, dataStart + entry.VstringMapOffset, entry.VstringMapLen));
            return RemapVstring(jpBytes, Convert.FromBase64String(entry.JpPadB64!), map, out _)
                   ?? throw new InvalidDataException($"โครงสร้างไฟล์ {Path.GetFileName(entry.RelPath)} ไม่ตรงกับที่แพตช์ไทยรู้จัก");
        }
        jpBytes = (byte[])jpBytes.Clone();
        if (!string.IsNullOrEmpty(entry.JpPadB64)) XorRPayloadInPlace(jpBytes, Convert.FromBase64String(entry.JpPadB64));
        var rebuilt = ApplyDeltaOps(jpBytes, DecompressBrotliSlice(res, dataStart + entry.PayloadOffset, entry.PayloadLen), entry.ModSize);
        if (!string.IsNullOrEmpty(entry.ThPadB64)) XorRPayloadInPlace(rebuilt, Convert.FromBase64String(entry.ThPadB64));
        return rebuilt;
    }

    /// <summary>Reads the JP-to-Thai string map (u32 count, then u32 len + JP bytes, u32 len + Thai bytes).
    /// Keys are the raw UTF-8 bytes held as Latin-1 strings, so lookups compare bytes exactly.</summary>
    private static Dictionary<string, byte[]> ReadVstringMap(byte[] blob)
    {
        int p = 0;
        int Next() { int v = BitConverter.ToInt32(blob, p); p += 4; return v; }
        int count = Next();
        var map = new Dictionary<string, byte[]>(count, StringComparer.Ordinal);
        for (int i = 0; i < count; i++)
        {
            int kl = Next(); var key = Encoding.Latin1.GetString(blob, p, kl); p += kl;
            int vl = Next(); var val = new byte[vl]; Buffer.BlockCopy(blob, p, val, 0, vl); p += vl;
            map[key] = val;
        }
        return map;
    }

    /// <summary>Puts the Thai strings into a game string pool (raw_base vstring .r) the same way the payload build
    /// does: every string whose JP text has a Thai line gets the Thai bytes appended and its offset repointed.
    /// Works on any pool with the JP header (the XOR pad comes from it), so it also works after CPDD's optional
    /// mods changed the pool's tables. Returns null when the pool layout is not the expected one.</summary>
    internal static byte[]? RemapVstring(byte[] src, byte[] pad, Dictionary<string, byte[]> map, out int replaced)
    {
        replaced = 0;
        const int h = 0x1018;
        if (src.Length < h + 4) return null;
        var dec = (byte[])src.Clone();
        XorRPayloadInPlace(dec, pad);
        long base2 = h + (long)BitConverter.ToUInt32(dec, h);
        if (base2 + 20 > dec.Length) return null;
        uint tb = BitConverter.ToUInt32(dec, (int)base2), sp = BitConverter.ToUInt32(dec, (int)base2 + 4),
             osp = BitConverter.ToUInt32(dec, (int)base2 + 8), sc = BitConverter.ToUInt32(dec, (int)base2 + 16);
        if (sp != base2 || base2 + tb != dec.Length || osp + 4L * sc > dec.Length) return null;

        var tail = new MemoryStream();
        long len = dec.Length;
        var offsets = new List<(int At, uint Off)>();
        Span<byte> four = stackalloc byte[4];
        for (uint idx = 0; idx < sc; idx++)
        {
            int at = (int)(osp + idx * 4);
            uint off = BitConverter.ToUInt32(dec, at);
            if (off == 0 || off + 4L > dec.Length) continue;
            int slen = BitConverter.ToInt32(dec, (int)off);
            if (slen <= 0 || off + 4L + slen > dec.Length) continue;
            if (!map.TryGetValue(Encoding.Latin1.GetString(dec, (int)off + 4, slen), out var th)) continue;
            offsets.Add((at, (uint)(len + tail.Length)));
            BitConverter.TryWriteBytes(four, th.Length); tail.Write(four); tail.Write(th);
            replaced++;
        }
        if (len + tail.Length > uint.MaxValue) return null;
        var outBytes = new byte[len + tail.Length];
        Buffer.BlockCopy(dec, 0, outBytes, 0, dec.Length);
        tail.Position = 0; tail.Read(outBytes, dec.Length, (int)tail.Length);
        foreach (var (at, off) in offsets) BitConverter.TryWriteBytes(outBytes.AsSpan(at, 4), off);
        BitConverter.TryWriteBytes(outBytes.AsSpan((int)base2, 4), (uint)(outBytes.Length - base2));
        XorRPayloadInPlace(outBytes, pad);
        return outBytes;
    }

    private static uint Crc32(byte[] data)
    {
        var table = new uint[256];
        for (uint n = 0; n < 256; n++)
        {
            uint c = n;
            for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
            table[n] = c;
        }
        uint crc = 0xFFFFFFFFu;
        foreach (var b in data) crc = table[(crc ^ b) & 0xFF] ^ (crc >> 8);
        return crc ^ 0xFFFFFFFFu;
    }

    private static byte[] ApplyDeltaOps(byte[] src, byte[] ops, long expectedSize)
    {
        using var ms = new MemoryStream(expectedSize > 0 && expectedSize <= int.MaxValue ? (int)expectedSize : 0);
        int p = 0;
        int n = ops.Length;
        while (p < n)
        {
            byte op = ops[p++];
            if (op == 0)
            {
                int off = BinaryPrimitives.ReadInt32LittleEndian(ops.AsSpan(p, 4));
                int len = BinaryPrimitives.ReadInt32LittleEndian(ops.AsSpan(p + 4, 4));
                p += 8;
                ms.Write(src, off, len);
            }
            else if (op == 1)
            {
                int len = BinaryPrimitives.ReadInt32LittleEndian(ops.AsSpan(p, 4));
                p += 4;
                ms.Write(ops, p, len);
                p += len;
            }
            else
            {
                throw new InvalidDataException($"Unknown delta op: {op}");
            }
        }
        return ms.ToArray();
    }

    internal static string? WikiDirOverride;   // test hooks
    private static string WikiDir => WikiDirOverride ??
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AzurPromiliaThaiPatcher", "wiki");

    /// <summary>True when a local payload exists (next to the app or in the cache).</summary>
    public static bool HasLocalPayload => ThaiPacks.SplitAvailable || FindExternalPayloadPath() != null;

    /// <summary>
    /// Unpacks the Local Wiki zip carried in the payload (story_reader.html + icons + fonts) to
    /// %LOCALAPPDATA%\AzurPromiliaThaiPatcher\wiki once per wiki version (the zip's SHA-256 is kept in
    /// .version) and returns the page's path; null when the payload has no wiki block.
    /// </summary>
    public static string? ExtractWikiFromPayload()
    {
        using var s = OpenPayloadStream();
        if (s == null) return null;
        var (header, dataStart) = ReadEmbeddedHeader(s);
        var w = header.Wiki;
        if (w == null || w.Format != "zip" || w.File != null) return null;   // split packs: ThaiWikiPack.zip
        if (WikiCurrent(w.Sha256) is { } page) return page;
        var bytes = new byte[w.PayloadLen];
        s.Seek(dataStart + w.PayloadOffset, SeekOrigin.Begin);
        s.ReadExactly(bytes);
        return ExtractWikiBytes(bytes, w.Sha256);
    }

    private static string? WikiCurrent(string sha)
    {
        var page = Path.Combine(WikiDir, "story_reader.html");
        var stamp = Path.Combine(WikiDir, ".version");
        return File.Exists(page) && File.Exists(stamp) &&
               string.Equals(File.ReadAllText(stamp).Trim(), sha, StringComparison.OrdinalIgnoreCase) ? page : null;
    }

    /// <summary>Unpacks ThaiWikiPack.zip (split packs) like the payload's wiki block; returns the page's path.</summary>
    public static string ExtractWikiFile(string zipPath, string sha)
    {
        if (WikiCurrent(sha) is { } page) return page;
        return ExtractWikiBytes(File.ReadAllBytes(zipPath), sha);
    }

    private static string ExtractWikiBytes(byte[] bytes, string sha256)
    {
        var dir = WikiDir;
        var page = Path.Combine(dir, "story_reader.html");
        var w = new { Sha256 = sha256 };
        if (!string.Equals(Convert.ToHexString(SHA256.HashData(bytes)), w.Sha256, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("ไฟล์ Wiki ในแพ็กเกจเสียหาย (SHA-256 ไม่ตรง)");

        var tmp = dir + ".tmp";
        if (Directory.Exists(tmp)) Directory.Delete(tmp, true);
        using (var ms = new MemoryStream(bytes))
        using (var zip = new ZipArchive(ms, ZipArchiveMode.Read))
            zip.ExtractToDirectory(tmp);
        File.WriteAllText(Path.Combine(tmp, ".version"), w.Sha256);
        // keep pictures already rebuilt from the game; the map decides which ones are still current
        var oldIcons = Path.Combine(dir, "wiki_assets", "icons");
        var newIcons = Path.Combine(tmp, "wiki_assets", "icons");
        if (Directory.Exists(oldIcons))
        {
            Directory.CreateDirectory(newIcons);
            foreach (var f in Directory.EnumerateFiles(oldIcons))
            {
                var t = Path.Combine(newIcons, Path.GetFileName(f));
                if (!File.Exists(t)) File.Move(f, t);
            }
        }
        if (Directory.Exists(dir)) Directory.Delete(dir, true);
        Directory.Move(tmp, dir);
        return page;
    }

    /// <summary>Rebuilds the wiki pictures from the player's installed game (read-only). Returns (made, skipped).</summary>
    public static (int ok, int skipped, int total) BuildWikiImages(string gameRoot, IProgress<(int done, int total)>? progress,
        System.Threading.CancellationToken ct)
    {
        var mapPath = Path.Combine(WikiDir, "wiki_imgmap.json");
        var scenePath = Path.Combine(WikiDir, "wiki_scenes.json");
        var dataDir = Path.Combine(NormPath(gameRoot), "AzurPromiliaJP_Data");
        if (!File.Exists(mapPath) || !Directory.Exists(dataDir)) return (0, 0, 0);
        List<WikiImageExtractor.Entry> all;
        using (var fs = File.OpenRead(mapPath)) all = WikiImageExtractor.LoadMap(fs);
        List<WikiSceneRenderer.Scene> scenes = new();
        if (File.Exists(scenePath)) using (var fs = File.OpenRead(scenePath)) scenes = WikiSceneRenderer.LoadScenes(fs);
        // a new map (new wiki or game build) rebuilds every picture once; otherwise only the missing ones
        var stampPath = Path.Combine(WikiDir, ".images");
        using var sha = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        sha.AppendData(File.ReadAllBytes(mapPath));
        if (File.Exists(scenePath)) sha.AppendData(File.ReadAllBytes(scenePath));
        var mapSha = Convert.ToHexString(sha.GetHashAndReset());
        bool fresh = File.Exists(stampPath) && File.ReadAllText(stampPath).Trim() == mapSha;
        bool Missing(string o) => !File.Exists(Path.Combine(WikiDir, o.Replace('/', Path.DirectorySeparatorChar)));
        var todo = fresh ? all.Where(e => Missing(e.o)).ToList() : all;
        var todoScenes = fresh ? scenes.Where(s => Missing(s.o)).ToList() : scenes;
        int total = all.Count + scenes.Count, work = todo.Count + todoScenes.Count;
        if (work == 0) return (0, 0, total);
        // one progress bar over both steps
        var p1 = progress == null ? null : new Progress<(int done, int total)>(v => progress.Report((v.done, work)));
        var (ok, skipped) = WikiImageExtractor.Run(dataDir, WikiDir, todo, p1, ct);
        if (todoScenes.Count > 0)
        {
            var p2 = progress == null ? null : new Progress<(int done, int total)>(v => progress.Report((todo.Count + v.done, work)));
            // Soul Essence 16:9 pictures that the game draws live (Live2D / Spine): drawn once from the installed game
            var (ok2, skipped2) = WikiSceneRenderer.Run(dataDir, WikiDir, todoScenes, p2, ct);
            ok += ok2; skipped += skipped2;
        }
        File.WriteAllText(stampPath, mapSha);
        return (ok, skipped, total);
    }

    /// <summary>A whole-file entry's bytes: one slice, or (split packs) its parts joined in order.</summary>
    private static byte[] EntryBytes(Stream res, long dataStart, EmbeddedPayloadEntry e)
    {
        if (e.Parts is not { Count: > 0 }) return DecompressBrotliSlice(res, dataStart + e.PayloadOffset, e.PayloadLen);
        var ms = new MemoryStream(checked((int)e.ModSize));
        foreach (var p in e.Parts) ms.Write(DecompressBrotliSlice(res, dataStart + p.Offset, p.Len));
        return ms.ToArray();
    }

    private static byte[] DecompressBrotliSlice(Stream resourceStream, long offset, int compressedLen)
    {
        resourceStream.Position = offset;
        var comp = new byte[compressedLen];
        resourceStream.ReadExactly(comp);
        using var inMs = new MemoryStream(comp);
        using var br = new BrotliStream(inMs, CompressionMode.Decompress);
        using var outMs = new MemoryStream();
        br.CopyTo(outMs);
        return outMs.ToArray();
    }

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public PatchEngine() : this(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)) { }

    /// <summary>Test hooks only: state, backups and CPDD's folder under another root.</summary>
    internal PatchEngine(string localApp)
    {
        AppDataDir = Path.Combine(localApp, "AzurPromiliaLangManager");
        BackupDir = Path.Combine(AppDataDir, "backups");
        ExtractDir = Path.Combine(AppDataDir, "extracted");
        ConfigPath = Path.Combine(AppDataDir, "config.json");
        StatePath = Path.Combine(AppDataDir, "state.json");
        FontOnlyStatePath = Path.Combine(AppDataDir, "font_only_state.json");
        JournalPath = Path.Combine(AppDataDir, "in_progress_journal.json");
        BootBackupStatePath = Path.Combine(AppDataDir, "boot_config_backup.json");
        TaaBackupStatePath = Path.Combine(AppDataDir, "taa_backup.json");
        NewsStatePath = Path.Combine(AppDataDir, "news_th_state.json");
        CpddAppData = Path.Combine(localApp, "AzurPromiliaEnglish");

        Directory.CreateDirectory(AppDataDir);
        Directory.CreateDirectory(BackupDir);
        Directory.CreateDirectory(ExtractDir);
    }

    public static string NormPath(string? path) =>
        string.IsNullOrWhiteSpace(path) ? "" : path.Trim().TrimEnd('\\', '/');

    public static string ComputeSha256(string filePath)
    {
        using var sha = SHA256.Create();
        using var fs = File.OpenRead(filePath);
        var hash = sha.ComputeHash(fs);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    public AppConfig LoadConfig()
    {
        var cfg = new AppConfig();
        if (File.Exists(ConfigPath))
        {
            try
            {
                var loaded = JsonSerializer.Deserialize<AppConfig>(File.ReadAllText(ConfigPath), JsonOpts);
                if (loaded != null) cfg = loaded;
            }
            catch { }
        }
        if (HasEmbeddedPayload && cfg.ConfigVersion < 2)
        {
            cfg.ThaiModRoot = EmbeddedSourceToken;
            cfg.ConfigVersion = 2;
        }
        AutoFillPaths(cfg);
        return cfg;
    }

    public void SaveConfig(AppConfig cfg)
    {
        File.WriteAllText(ConfigPath, JsonSerializer.Serialize(cfg, JsonOpts));
    }

    public PatchState? LoadState()
    {
        if (!File.Exists(StatePath)) return null;
        try
        {
            return JsonSerializer.Deserialize<PatchState>(File.ReadAllText(StatePath), JsonOpts);
        }
        catch { return null; }
    }

    public void SaveState(PatchState state)
    {
        File.WriteAllText(StatePath, JsonSerializer.Serialize(state, JsonOpts));
    }

    public PatchState? LoadFontOnlyState()
    {
        if (!File.Exists(FontOnlyStatePath)) return null;
        try
        {
            return JsonSerializer.Deserialize<PatchState>(File.ReadAllText(FontOnlyStatePath), JsonOpts);
        }
        catch { return null; }
    }

    public void SaveFontOnlyState(PatchState state)
    {
        File.WriteAllText(FontOnlyStatePath, JsonSerializer.Serialize(state, JsonOpts));
    }

    public PatchJournal? LoadJournal()
    {
        if (!File.Exists(JournalPath)) return null;
        try
        {
            return JsonSerializer.Deserialize<PatchJournal>(File.ReadAllText(JournalPath), JsonOpts);
        }
        catch { return null; }
    }

    private void SaveJournal(PatchJournal journal)
    {
        var tmp = JournalPath + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(journal, JsonOpts));
        File.Move(tmp, JournalPath, overwrite: true);
    }

    private void ClearJournal()
    {
        try { if (File.Exists(JournalPath)) File.Delete(JournalPath); } catch { }
    }

    public static bool IsStaticPackageEntry(string relPath) =>
        relPath.Contains("static_package", StringComparison.OrdinalIgnoreCase);

    public void AutoFillPaths(AppConfig cfg, bool forceRedetectGame = false)
    {
        if (forceRedetectGame || string.IsNullOrWhiteSpace(cfg.GameRoot) || !File.Exists(Path.Combine(cfg.GameRoot, "AzurPromiliaJP.exe")))
        {
            var detected = DetectGameRoot();
            if (!string.IsNullOrEmpty(detected)) cfg.GameRoot = detected;
        }

        var downloads = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");

        if (HasEmbeddedPayload)
        {
            if (string.IsNullOrWhiteSpace(cfg.ThaiModRoot) ||
                (!string.Equals(cfg.ThaiModRoot, EmbeddedSourceToken, StringComparison.OrdinalIgnoreCase) &&
                 ResolveThaiModDataDir(cfg.ThaiModRoot) == null))
            {
                cfg.ThaiModRoot = EmbeddedSourceToken;
            }
        }
        else if (string.IsNullOrWhiteSpace(cfg.ThaiModRoot) || ResolveThaiModDataDir(cfg.ThaiModRoot) == null)
        {
            if (Directory.Exists(downloads))
            {
                var modDir = new DirectoryInfo(downloads)
                    .GetDirectories("AzurPromilia*Thai*")
                    .OrderByDescending(d => d.LastWriteTimeUtc)
                    .FirstOrDefault(d => ResolveThaiModDataDir(d.FullName) != null);
                if (modDir != null) cfg.ThaiModRoot = modDir.FullName;
            }
        }

        if (string.IsNullOrWhiteSpace(cfg.CpddExe) || !File.Exists(cfg.CpddExe))
        {
            var dlExe = Path.Combine(downloads, "AzurPromiliaEnglish.exe");
            if (File.Exists(dlExe)) cfg.CpddExe = dlExe;
        }

        if ((string.IsNullOrWhiteSpace(cfg.LauncherExe) || !File.Exists(cfg.LauncherExe)) && !string.IsNullOrWhiteSpace(cfg.GameRoot))
        {
            var parent = Directory.GetParent(cfg.GameRoot)?.FullName;
            if (!string.IsNullOrEmpty(parent))
            {
                var lc = Path.Combine(parent, "AZUPRO_JP_Gamelauncher", "AZUPRO_JP_Gamelauncher.exe");
                if (File.Exists(lc)) cfg.LauncherExe = lc;
            }
        }
    }

    private string? DetectGameRoot()
    {
        // 1. Check CPDD settings.json
        var cpddSettings = Path.Combine(CpddAppData, "settings.json");
        if (File.Exists(cpddSettings))
        {
            try
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(cpddSettings));
                if (doc.RootElement.TryGetProperty("game_root", out var gr))
                {
                    var p = NormPath(gr.GetString());
                    if (File.Exists(Path.Combine(p, "AzurPromiliaJP.exe"))) return p;
                }
            }
            catch { }
        }

        // 2. Scan common YostarGames paths on local fixed drives
        foreach (var drive in DriveInfo.GetDrives().Where(d => d.DriveType == DriveType.Fixed && d.IsReady))
        {
            var candidates = new[]
            {
                Path.Combine(drive.RootDirectory.FullName, "YostarGames", "AZUPRO_JP"),
                Path.Combine(drive.RootDirectory.FullName, "Games", "YostarGames", "AZUPRO_JP"),
                Path.Combine(drive.RootDirectory.FullName, "Program Files", "YostarGames", "AZUPRO_JP"),
            };
            foreach (var c in candidates)
            {
                if (File.Exists(Path.Combine(c, "AzurPromiliaJP.exe"))) return c;
            }
        }
        return null;
    }

    public static string? ResolveThaiModDataDir(string? modRoot)
    {
        if (string.IsNullOrWhiteSpace(modRoot) || !Directory.Exists(modRoot)) return null;
        if (string.Equals(Path.GetFileName(NormPath(modRoot)), "AzurPromiliaJP_Data", StringComparison.OrdinalIgnoreCase))
            return NormPath(modRoot);

        var direct = Path.Combine(modRoot, "AzurPromiliaJP_Data");
        if (Directory.Exists(direct)) return direct;

        foreach (var dir in Directory.GetDirectories(modRoot))
        {
            var nested = Path.Combine(dir, "AzurPromiliaJP_Data");
            if (Directory.Exists(nested)) return nested;
        }
        return null;
    }

    private static readonly Dictionary<string, (long Len, DateTime Mtime, string Sha)> ShaCache = new(StringComparer.OrdinalIgnoreCase);

    internal static string CachedSha256(string path)
    {
        var fi = new FileInfo(path);
        lock (ShaCache)
        {
            if (ShaCache.TryGetValue(path, out var c) && c.Len == fi.Length && c.Mtime == fi.LastWriteTimeUtc)
                return c.Sha;
        }
        var sha = ComputeSha256(path);
        lock (ShaCache) ShaCache[path] = (fi.Length, fi.LastWriteTimeUtc, sha);
        return sha;
    }

    /// <summary>
    /// Reads CPDD's own install record (read-only). CPDD counts as active only when its English text is installed;
    /// CPDD mods may stay on next to the Thai patch. With checkFiles, also lists which of CPDD's files
    /// currently hold CPDD's patched bytes.
    /// </summary>
    public CpddStatus GetCpddStatus(string gameRoot, bool checkFiles = false)
    {
        var result = new CpddStatus();
        if (string.IsNullOrWhiteSpace(gameRoot) || !Directory.Exists(CpddAppData)) return result;

        var normGame = NormPath(gameRoot);
        foreach (var file in Directory.GetFiles(CpddAppData, "gameplay-installed.json", SearchOption.AllDirectories))
        {
            try
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(file));
                var root = doc.RootElement;
                var g = root.TryGetProperty("game", out var gp) ? NormPath(gp.GetString()) : "";
                if (!string.Equals(g, normGame, StringComparison.OrdinalIgnoreCase)) continue;

                var st = root.TryGetProperty("status", out var sp) ? (sp.GetString() ?? "unknown") : "unknown";
                bool engInstalled = root.TryGetProperty("english_installed", out var ep) && ep.ValueKind is JsonValueKind.True or JsonValueKind.False
                    ? ep.GetBoolean()
                    : (st is "installed" or "applied" or "patched");

                if (checkFiles && root.TryGetProperty("files", out var fl) && fl.ValueKind == JsonValueKind.Array)
                {
                    foreach (var f in fl.EnumerateArray())
                    {
                        try
                        {
                            var target = f.TryGetProperty("target", out var t) ? t.GetString() : null;
                            var patched = f.TryGetProperty("patched", out var pt) ? pt.GetString() : null;
                            var original = f.TryGetProperty("original", out var o) && o.ValueKind == JsonValueKind.String ? o.GetString() : null;
                            if (string.IsNullOrEmpty(target) || string.IsNullOrEmpty(patched)) continue;
                            if (string.Equals(patched, original, StringComparison.OrdinalIgnoreCase)) continue;
                            if (!File.Exists(target)) continue;
                            if (f.TryGetProperty("patched_size", out var ps) && ps.TryGetInt64(out var psize) &&
                                new FileInfo(target).Length != psize)
                                continue;
                            if (string.Equals(CachedSha256(target), patched, StringComparison.OrdinalIgnoreCase))
                                result.ModifiedFiles.Add(NormPath(target));
                        }
                        catch { }
                    }
                }

                result.Found = true;
                result.EnglishInstalled = engInstalled;
                result.Status = st;
                result.Active = engInstalled;
                return result;
            }
            catch { }
        }
        return result;
    }

    public static string DescribeCpddBlock(CpddStatus cpdd) =>
        "CPDD ยังติดตั้งภาษาอังกฤษอยู่\n" +
        "เปิด CPDD แล้วกด Restore Japanese ก่อน จึงติดตั้งภาษาไทยได้ (ม็อดของ CPDD เปิดคู่กับภาษาไทยได้ ไม่ต้องปิด)";

    /// <summary>Tells which CPDD-modded files the Thai patch also writes. Those hold the Thai version while Thai
    /// is installed; restoring puts back the file as it was before Thai (CPDD's version).</summary>
    private void LogCpddModOverlap(string gameDir, AppConfig cfg, CpddStatus cpdd, Action<string> onLog)
    {
        if (cpdd.ModifiedFiles.Count == 0) return;
        var thaiTargets = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (IsEmbeddedSource(cfg.ThaiModRoot))
        {
            var header = TryLoadEmbeddedHeader();
            if (header != null)
                foreach (var e in header.Entries) thaiTargets.Add(NormPath(Path.Combine(gameDir, e.RelPath)));
        }
        var overlap = cpdd.ModifiedFiles.Where(thaiTargets.Contains).ToList();
        int alongside = cpdd.ModifiedFiles.Count - overlap.Count;
        if (alongside > 0)
            onLog($"พบไฟล์ที่ CPDD แก้อยู่ {alongside} ไฟล์ที่แพตช์ไทยไม่แตะ — ใช้คู่กันได้");
        foreach (var f in overlap)
            onLog($"ไฟล์นี้ CPDD แก้ไว้และแพตช์ไทยต้องเขียนทับ: {Path.GetFileName(f)} — คืนค่า JP แล้วจะกลับเป็นเวอร์ชันของ CPDD");
    }

    public static bool IsGameRunning() =>
        Process.GetProcessesByName("AzurPromiliaJP").Length > 0;

    public (List<string> Warnings, string BuildLabel, int FileCount) InspectModCompatibility(string gameRoot, string? modDataDir)
    {
        var warnings = new List<string>();
        if (string.IsNullOrEmpty(modDataDir) || !Directory.Exists(modDataDir))
            return (warnings, "", 0);

        var allFiles = Directory.GetFiles(modDataDir, "*", SearchOption.AllDirectories);
        var manifestRx = new Regex(@"^0release_(.+)_(\d+)\.bytes$", RegexOptions.IgnoreCase);
        var versions = new HashSet<string>();

        foreach (var mf in allFiles.Where(f => Path.GetFileName(f).StartsWith("0release_", StringComparison.OrdinalIgnoreCase) && f.EndsWith(".bytes", StringComparison.OrdinalIgnoreCase)))
        {
            var m = manifestRx.Match(Path.GetFileName(mf));
            if (!m.Success) continue;
            var pkg = m.Groups[1].Value;
            var modVer = m.Groups[2].Value;
            if (pkg == "default_package") versions.Add(modVer);

            if (!string.IsNullOrWhiteSpace(gameRoot))
            {
                var gameManifestDir = Path.Combine(gameRoot, "AzurPromiliaJP_Data", ".res", pkg, "ManifestFiles");
                if (Directory.Exists(gameManifestDir))
                {
                    var gameVers = Directory.GetFiles(gameManifestDir, $"0release_{pkg}_*.bytes")
                        .Select(p => manifestRx.Match(Path.GetFileName(p)))
                        .Where(gm => gm.Success && long.TryParse(gm.Groups[2].Value, out _))
                        .Select(gm => (Raw: gm.Groups[2].Value, Num: long.Parse(gm.Groups[2].Value)))
                        .ToList();
                    if (gameVers.Count > 0)
                    {
                        var latest = gameVers.OrderByDescending(v => v.Num).First().Raw;
                        if (latest != modVer)
                            warnings.Add($"{pkg}: เกมเป็นบิลด์ {latest} แต่ม็อดไทยเป็นบิลด์ {modVer}");
                    }
                }
            }
        }

        var label = versions.Count > 0 ? $"Build {string.Join(", ", versions)}" : "Thai Mod";
        return (warnings, label, allFiles.Length);
    }

    public (List<string> Warnings, string BuildLabel, int FileCount) InspectEmbeddedCompatibility(string gameRoot)
    {
        var warnings = new List<string>();
        var header = TryLoadEmbeddedHeader();
        if (header == null) return (warnings, "", 0);

        var manifestRx = new Regex(@"^0release_(.+)_(\d+)\.bytes$", RegexOptions.IgnoreCase);
        foreach (var entry in header.Entries)
        {
            var fn = Path.GetFileName(entry.RelPath);
            var m = manifestRx.Match(fn);
            if (!m.Success) continue;
            var pkg = m.Groups[1].Value;
            var modVer = m.Groups[2].Value;
            if (!string.IsNullOrWhiteSpace(gameRoot))
            {
                var gameManifestDir = Path.Combine(gameRoot, "AzurPromiliaJP_Data", ".res", pkg, "ManifestFiles");
                if (Directory.Exists(gameManifestDir))
                {
                    var gameVers = Directory.GetFiles(gameManifestDir, $"0release_{pkg}_*.bytes")
                        .Select(p => manifestRx.Match(Path.GetFileName(p)))
                        .Where(gm => gm.Success && long.TryParse(gm.Groups[2].Value, out _))
                        .Select(gm => (Raw: gm.Groups[2].Value, Num: long.Parse(gm.Groups[2].Value)))
                        .ToList();
                    if (gameVers.Count > 0)
                    {
                        var latest = gameVers.OrderByDescending(v => v.Num).First().Raw;
                        if (latest != modVer)
                            warnings.Add($"{pkg}: เกมเป็นบิลด์ {latest} แต่ม็อดไทยเป็นบิลด์ {modVer}");
                    }
                }
            }
        }
        var cleanLabel = header.BuildLabel
            .Replace("100% Hand-Polished + ", "", StringComparison.OrdinalIgnoreCase)
            .Replace("100% ", "", StringComparison.OrdinalIgnoreCase)
            .Trim();
        return (warnings, cleanLabel, header.Entries.Count);
    }

    public LangStatusResult InspectStatus(AppConfig cfg)
    {
        var res = new LangStatusResult();
        var gameDir = NormPath(cfg.GameRoot);
        var validGame = !string.IsNullOrEmpty(gameDir) && File.Exists(Path.Combine(gameDir, "AzurPromiliaJP.exe"));
        var cpdd = GetCpddStatus(gameDir);
        var state = LoadState();

        List<string> warns;
        string buildLabel;
        int fileCount;
        if (IsEmbeddedSource(cfg.ThaiModRoot))
        {
            (warns, buildLabel, fileCount) = InspectEmbeddedCompatibility(gameDir);
        }
        else
        {
            var modDataDir = ResolveThaiModDataDir(cfg.ThaiModRoot);
            (warns, buildLabel, fileCount) = InspectModCompatibility(gameDir, modDataDir);
        }

        res.Cpdd = cpdd;
        res.BuildWarnings = warns;
        res.ModBuildLabel = buildLabel;
        res.ModFileCount = fileCount;
        res.HasBackup = Directory.Exists(BackupDir) && Directory.GetFiles(BackupDir).Length > 0;

        if (!validGame)
        {
            res.Code = LangStatusCode.InvalidGame;
            res.Title = "ไม่พบโฟลเดอร์เกม";
            res.BuildSummary = "กรุณาเลือกโฟลเดอร์ที่มี AzurPromiliaJP.exe";
            res.Detail = "กด Auto-detect หรือ Browse folders... เพื่อระบุตำแหน่งตัวเกม";
            return res;
        }

        bool thaiActive = state is { Applied: true } &&
                          string.Equals(NormPath(state.GameRoot), gameDir, StringComparison.OrdinalIgnoreCase);

        res.LegacyLeftovers = GetLegacyLeftovers(gameDir);
        (res.ThaiNewsApplied, res.ThaiNewsCount) = GetThaiNewsState();

        var journal = LoadJournal();
        bool interrupted = journal is { Active: true } &&
                           (string.IsNullOrEmpty(journal.GameRoot) ||
                            string.Equals(NormPath(journal.GameRoot), gameDir, StringComparison.OrdinalIgnoreCase));
        res.HasInterruptedPatch = interrupted;

        int mismatches = 0;
        if (thaiActive && state != null)
        {
            foreach (var entry in state.Files)
            {
                var target = Path.Combine(gameDir, entry.RelPath);
                if (!File.Exists(target) || new FileInfo(target).Length != entry.ModSize)
                    mismatches++;
            }
        }

        if (interrupted)
        {
            res.Code = LangStatusCode.Interrupted;
            res.Title = "พบการติดตั้งที่ค้างกลางทาง";
            res.BuildSummary = $"บันทึกไฟล์ค้างไว้ {journal!.Files.Count} รายการ · มีไฟล์สำรองพร้อมกู้คืน";
            res.Detail = "กดปุ่ม 'กู้คืนแพตช์ค้าง' เพื่อคืนไฟล์ต้นฉบับให้สมบูรณ์ก่อนติดตั้งใหม่";
        }
        else if (thaiActive && cpdd.Active)
        {
            res.Code = LangStatusCode.Conflict;
            res.Title = "พบสถานะชนกัน (ไทย + CPDD)";
            res.BuildSummary = "ตรวจพบทั้งแพตช์ภาษาไทยและ CPDD English";
            res.Detail = "แนะนำให้กดคืนค่าภาษาญี่ปุ่นก่อน แล้วค่อยเลือกภาษาที่ต้องการใหม่";
        }
        else if (thaiActive)
        {
            if (mismatches == 0)
            {
                res.Code = LangStatusCode.Thai;
                res.Title = "ติดตั้งภาษาไทยแล้ว";
                res.BuildSummary = string.IsNullOrEmpty(state!.PayloadLabel)
                    ? $"ติดตั้งครบ {state.Files.Count} ไฟล์ · สำรองไฟล์ต้นฉบับปลอดภัย"
                    : $"ติดตั้งครบ {state.Files.Count} ไฟล์ · {state.PayloadLabel}";
                res.Detail = "พร้อมเล่นแล้ว — กดปุ่ม 'เข้าเกม' ด้านล่างเพื่อเปิดเกมตรง (ไม่ผ่าน Official Launcher)";

                // A newer ThaiPatchPayload.bin next to the app than the one that was installed?
                // States written before payload ids existed have no id: treat them as older.
                if (string.Equals(state.ModSource, EmbeddedSourceToken, StringComparison.Ordinal) &&
                    IsEmbeddedSource(cfg.ThaiModRoot) && IsPayloadAvailableLocally)
                {
                    var local = TryLoadEmbeddedHeader();
                    if (local != null && !string.IsNullOrEmpty(local.PayloadId) &&
                        !string.Equals(local.PayloadId, state.PayloadId, StringComparison.OrdinalIgnoreCase))
                    {
                        res.PayloadOutdated = true;
                        res.Title = "มีแพตช์ภาษาไทยชุดใหม่";
                        res.BuildSummary = $"ที่ติดตั้งอยู่: {(string.IsNullOrEmpty(state.PayloadLabel) ? "ชุดก่อนหน้า" : state.PayloadLabel)} → ชุดใหม่: {local.BuildLabel}";
                        res.Detail = "กด 'อัปเดต' เพื่อติดตั้งชุดใหม่ (โปรแกรมคืนค่าไฟล์ JP ให้ก่อนอัตโนมัติ)";
                    }
                }
            }
            else
            {
                res.Code = LangStatusCode.ThaiModified;
                res.Title = $"พบไฟล์ภาษาไทยเปลี่ยนแปลง ({mismatches} ไฟล์)";
                res.BuildSummary = "ตัวเกมอาจอัปเดตหรือมีไฟล์ถูกแก้ไขภายนอก";
                res.Detail = "แนะนำให้กดคืนค่าภาษาญี่ปุ่น แล้วค่อยติดตั้งภาษาไทยใหม่อีกครั้ง";
            }
        }
        else if (cpdd.Active)
        {
            res.Code = LangStatusCode.EnglishCpdd;
            res.Title = "ใช้งานผ่าน CPDD (ภาษาอังกฤษ)";
            res.BuildSummary = $"สถานะ CPDD: {cpdd.Status}";
            res.Detail = "จะใช้ภาษาไทย ต้องกด Restore Japanese ใน CPDD ก่อน (ม็อดของ CPDD เปิดคู่กับภาษาไทยได้)";
        }
        else
        {
            res.Code = LangStatusCode.Japanese;
            res.Title = "ภาษาญี่ปุ่นต้นฉบับ";
            res.BuildSummary = warns.Count == 0 && fileCount > 0
                ? $"ตัวเกมตรงกับแพตช์ภาษาไทย ({buildLabel})"
                : (warns.Count > 0 ? "คำเตือน: เวอร์ชันเกมไม่ตรงกับแพตช์ไทย" : "ยังไม่ได้เลือกแหล่งแพตช์ภาษาไทย");
            res.Detail = "ปิดตัวเกมให้เรียบร้อยก่อนกดติดตั้งแพตช์ภาษาไทย";
        }

        return res;
    }

    public string ExtractThaiZip(string zipPath, Action<int, string> onProgress, Action<string> onLog)
    {
        var baseName = Path.GetFileNameWithoutExtension(zipPath);
        var dest = Path.Combine(ExtractDir, baseName);
        if (Directory.Exists(dest)) Directory.Delete(dest, true);

        onProgress(20, $"กำลังแตกไฟล์ ZIP: {Path.GetFileName(zipPath)}...");
        onLog($"กำลังแตกไฟล์ {zipPath}");
        ZipFile.ExtractToDirectory(zipPath, dest, true);

        var resolved = ResolveThaiModDataDir(dest);
        if (resolved == null)
            throw new InvalidOperationException("ไม่พบโฟลเดอร์ AzurPromiliaJP_Data ภายในไฟล์ ZIP นี้");

        var root = Directory.GetParent(resolved)!.FullName;
        onProgress(100, "แตกไฟล์ม็อดภาษาไทยเรียบร้อย");
        onLog($"พร้อมใช้งานม็อดภาษาไทยจาก: {root}");
        return root;
    }

    public void ApplyThai(AppConfig cfg, Action<int, string> onProgress, Action<string> onLog)
    {
        if (IsGameRunning())
            throw new InvalidOperationException("เกม AzurPromiliaJP.exe กำลังทำงานอยู่ กรุณาปิดเกมก่อนติดตั้งภาษาไทย");

        var gameDir = NormPath(cfg.GameRoot);
        if (!File.Exists(Path.Combine(gameDir, "AzurPromiliaJP.exe")))
            throw new InvalidOperationException($"ไม่พบ AzurPromiliaJP.exe ใน: {gameDir}");

        var cpdd = GetCpddStatus(gameDir, checkFiles: true);
        if (cpdd.Active)
            throw new InvalidOperationException(DescribeCpddBlock(cpdd));
        LogCpddModOverlap(gameDir, cfg, cpdd, onLog);

        var existingState = LoadState();
        if (existingState is { Applied: true })
        {
            onLog("พบภาษาไทยติดตั้งอยู่แล้ว — คืนค่าไฟล์ต้นฉบับ JP ก่อนติดตั้งใหม่...");
            RestoreJapanese(cfg, onProgress, onLog);
        }

        var existingFontState = LoadFontOnlyState();
        if (existingFontState is { Applied: true })
        {
            onLog("พบฟอนต์ไทยแบบ Font-only จากแพตเชอร์รุ่นก่อน — คืนไฟล์เดิมก่อนติดตั้งแพตช์เต็ม...");
            RemoveLegacyFontOnly(onProgress, onLog);
        }

        if (IsEmbeddedSource(cfg.ThaiModRoot))
        {
            ApplyThaiEmbedded(gameDir, onProgress, onLog);
            return;
        }

        var modDataDir = ResolveThaiModDataDir(cfg.ThaiModRoot);
        if (modDataDir == null)
            throw new InvalidOperationException($"ไม่พบโฟลเดอร์ AzurPromiliaJP_Data ใน: {cfg.ThaiModRoot}");

        var modParent = Directory.GetParent(modDataDir)!.FullName;
        var modFiles = Directory.GetFiles(modDataDir, "*", SearchOption.AllDirectories);
        if (modFiles.Length == 0)
            throw new InvalidOperationException("ไม่พบไฟล์ใดๆ ในโฟลเดอร์ม็อดภาษาไทย");

        onLog($"เริ่มติดตั้งม็อดภาษาไทย ({modFiles.Length} ไฟล์)...");
        var defaultManifestMod = modFiles.FirstOrDefault(f =>
            Path.GetFileName(f).StartsWith("0release_default_package_", StringComparison.OrdinalIgnoreCase) &&
            f.EndsWith(".bytes", StringComparison.OrdinalIgnoreCase));
        if (defaultManifestMod != null)
        {
            var expectedDefaultManifest = Path.Combine(gameDir, Path.GetRelativePath(modParent, defaultManifestMod));
            if (!File.Exists(expectedDefaultManifest))
            {
                var expectedBuild = Path.GetFileNameWithoutExtension(defaultManifestMod).Replace("0release_default_package_", "");
                var mfDir = Path.GetDirectoryName(expectedDefaultManifest)!;
                var foundBuilds = Directory.Exists(mfDir)
                    ? Directory.GetFiles(mfDir, "0release_default_package_*.bytes")
                        .Select(p => Path.GetFileNameWithoutExtension(p).Replace("0release_default_package_", ""))
                        .OrderByDescending(x => x)
                        .ToList()
                    : new List<string>();
                var foundText = foundBuilds.Count > 0 ? $"Build {string.Join(", ", foundBuilds)}" : "ไม่พบไฟล์ manifest ของเกม";
                throw new InvalidOperationException($"แพตช์นี้สร้างสำหรับ Build {expectedBuild} แต่เกมในเครื่องเป็น {foundText} — กรุณากด 'ตรวจอัปเดต' เพื่อรับแพตช์รุ่นใหม่");
            }
        }

        var records = new List<PatchedFileRecord>();
        var createdDirs = new List<string>();
        var createdDirSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var journal = new PatchJournal
        {
            Active = true,
            StartedAt = DateTimeOffset.Now.ToString("o"),
            GameRoot = gameDir,
            Files = records,
            CreatedDirs = createdDirs
        };
        SaveJournal(journal);

        for (int i = 0; i < modFiles.Length; i++)
        {
            var mf = modFiles[i];
            var rel = Path.GetRelativePath(modParent, mf);
            var dst = Path.Combine(gameDir, rel);
            var dstDir = Path.GetDirectoryName(dst)!;
            int pct = (int)((i + 1) * 100.0 / modFiles.Length);

            onProgress(pct, $"({i + 1}/{modFiles.Length}) {Path.GetFileName(mf)}");

            if (!Directory.Exists(dstDir))
            {
                var relDir = Path.GetRelativePath(gameDir, dstDir);
                var parts = relDir.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                var acc = gameDir;
                var accRel = "";
                foreach (var p in parts)
                {
                    acc = Path.Combine(acc, p);
                    accRel = string.IsNullOrEmpty(accRel) ? p : Path.Combine(accRel, p);
                    if (!Directory.Exists(acc))
                    {
                        Directory.CreateDirectory(acc);
                        if (createdDirSet.Add(accRel)) createdDirs.Add(accRel);
                    }
                }
            }

            bool existedBefore = File.Exists(dst);
            string backupSha = "";
            long backupSize = 0;

            if (existedBefore)
            {
                backupSize = new FileInfo(dst).Length;
                backupSha = ComputeSha256(dst);
                var backupFile = Path.Combine(BackupDir, backupSha);
                if (!File.Exists(backupFile) || new FileInfo(backupFile).Length != backupSize)
                {
                    onLog($"สำรองไฟล์ JP: {Path.GetFileName(rel)}");
                    File.Copy(dst, backupFile, true);
                }
            }
            else
            {
                onLog($"เพิ่มไฟล์ม็อดใหม่: {Path.GetFileName(rel)}");
            }

            var modInfo = new FileInfo(mf);
            var modSha = ComputeSha256(mf);
            records.Add(new PatchedFileRecord
            {
                RelPath = rel,
                ExistedBefore = existedBefore,
                BackupSha256 = backupSha,
                BackupSize = backupSize,
                ModSha256 = modSha,
                ModSize = modInfo.Length
            });
            SaveJournal(journal);

            File.Copy(mf, dst, true);

            var verifySha = ComputeSha256(dst);
            if (verifySha != modSha)
                throw new IOException($"ตรวจสอบ SHA-256 ไม่ผ่านหลังคัดลอกไฟล์: {rel}");
        }

        SaveState(new PatchState
        {
            Schema = 1,
            Applied = true,
            AppliedAt = DateTimeOffset.Now.ToString("o"),
            GameRoot = gameDir,
            ModSource = cfg.ThaiModRoot,
            Files = records,
            CreatedDirs = createdDirs
        });
        ClearJournal();

        onProgress(100, "ติดตั้งภาษาไทยเสร็จสมบูรณ์!");
        onLog($"ติดตั้งภาษาไทยสำเร็จครบ {records.Count} ไฟล์ (SHA-256 Verified)");
    }

    private void ApplyThaiEmbedded(string gameDir, Action<int, string> onProgress, Action<string> onLog)
    {
        using var resStream = OpenPayloadStream()
                              ?? throw new InvalidOperationException("ไม่พบแพ็กภาษาไทย กรุณาต่ออินเทอร์เน็ตแล้วกดติดตั้งอีกครั้ง หรือวาง ThaiFontsBase.bin กับ ThaiTextPack.bin ไว้โฟลเดอร์เดียวกับตัวแอป");

        var (header, dataStart) = ReadEmbeddedHeader(resStream);
        int total = header.Entries.Count;
        onLog($"เริ่มติดตั้งม็อดภาษาไทยแบบฝังในตัวแอป ({total} ไฟล์ · {header.BuildLabel})...");

        // Where each file is in this game: manifests by the game's newest build number, the string pool by its header.
        // A game update renames both; payloads with manifest keys (Blobs) can still install, older ones can't.
        var rels = header.Entries.Select(e => ResolveManifestRel(gameDir, e.RelPath)).ToList();
        int dfIdx = header.Entries.FindIndex(e => e.Mode == "manifest_patch");
        bool newerGame = rels.Where((r, k) => !string.Equals(r, header.Entries[k].RelPath, StringComparison.OrdinalIgnoreCase)).Any();
        string GameBuildOf(string rel) => ManifestFileName.Match(Path.GetFileName(rel)) is { Success: true } mm ? mm.Groups[2].Value : "?";
        if (newerGame && dfIdx >= 0)
        {
            var payloadBuild = GameBuildOf(header.Entries[dfIdx].RelPath);
            var gameBuild = GameBuildOf(rels[dfIdx]);
            if (header.Entries[dfIdx].Blobs == null)
                throw new InvalidOperationException($"แพตช์นี้สร้างสำหรับ Build {payloadBuild} แต่เกมในเครื่องเป็น Build {gameBuild} — กรุณากด 'ตรวจอัปเดต' เพื่อรับแพตช์รุ่นใหม่");
            onLog($"เกมในเครื่องเป็น Build {gameBuild} ส่วนแพตช์สร้างจาก Build {payloadBuild} — หาตำแหน่งข้อมูลจากไฟล์ในเครื่องเอง " +
                  "ข้อความที่เกมเพิ่มมาใหม่จะยังเป็นภาษาญี่ปุ่นจนกว่าจะมีแพตช์รุ่นใหม่");
        }
        for (int k = 0; k < header.Entries.Count; k++)
        {
            var e = header.Entries[k];
            if (e.VstringMapLen <= 0 || string.IsNullOrEmpty(e.VstringHeaderSha256) || string.IsNullOrEmpty(e.VstringManifestRel)) continue;
            var poolRel = FindPoolRel(gameDir, e.RelPath, ResolveManifestRel(gameDir, e.VstringManifestRel), e.VstringHeaderSha256);
            if (poolRel != null) rels[k] = poolRel;
            else if (newerGame)
                throw new InvalidOperationException("หาไฟล์ข้อความของเกม (string pool) ในเกมรุ่นนี้ไม่เจอ — ต้องรอแพตช์รุ่นใหม่");
        }
        for (int k = 0; k < header.Entries.Count; k++)
        {
            var e = header.Entries[k];
            if (e.AppendBaseLen > 0 && dfIdx >= 0 && header.Entries[dfIdx].Blobs != null && !File.Exists(Path.Combine(gameDir, rels[k])))
            {
                var moved = FindAppendTargetRel(gameDir, e.RelPath, rels[dfIdx],
                                                () => EntryBytes(resStream, dataStart, e).AsSpan(0, (int)e.AppendBaseLen).ToArray());
                if (moved != null)
                {
                    onLog($"เกมเปลี่ยนชื่อไฟล์ {Path.GetFileName(rels[k])} เป็น {Path.GetFileName(moved)} — ใช้ไฟล์ใหม่ของเกม");
                    rels[k] = moved;
                }
            }
            // manifests the patch replaces whole: a missing one means the game moved it (e.g. a new font package).
            // Bundle files of ours (the Thai static font, nkewfips…) are not game files: a clean game doesn't have them.
            if (e.Mode == "full" && e.AppendBaseLen == 0 && rels[k].Contains(@"\ManifestFiles\", StringComparison.OrdinalIgnoreCase) &&
                !File.Exists(Path.Combine(gameDir, rels[k])))
                throw new InvalidOperationException($"ไม่พบไฟล์ {Path.GetFileName(rels[k])} ในเกม (เกมอาจย้ายไฟล์ชุดนี้) — ต้องรอแพตช์รุ่นใหม่");
            if (e.AppendBaseLen > 0 && !File.Exists(Path.Combine(gameDir, rels[k])))
                throw new InvalidOperationException($"ไม่พบไฟล์ {Path.GetFileName(rels[k])} ในเกม — ต้องรอแพตช์รุ่นใหม่");
        }
        // dry run of the default manifest before any file changes: qdfevq must be found, and the fonts too (without
        // them Thai would show as boxes); other entries the game changed are left to the game
        if (dfIdx >= 0 && header.Entries[dfIdx].Blobs is { Count: > 0 })
        {
            int hIdx = header.Entries.FindIndex(e => e.AppendBaseLen > 0);
            if (hIdx >= 0)
            {
                var hb = File.ReadAllBytes(Path.Combine(gameDir, rels[hIdx]));
                var skippedNow = PatchDefaultManifestByKey(File.ReadAllBytes(Path.Combine(gameDir, rels[dfIdx])), header.Entries[dfIdx],
                                                           hb, hb.LongLength, 0, null);
                var fonts = skippedNow.Where(n => n.StartsWith("sdf_", StringComparison.Ordinal) || n == "legacy_input_font").ToList();
                if (fonts.Count > 0)
                    throw new InvalidOperationException($"ฟอนต์ของเกมรุ่นนี้เปลี่ยน ({string.Join(", ", fonts)}) — ต้องรอแพตช์รุ่นใหม่");
            }
        }

        // Thai layout: edit the layout prefabs found in this game (reads only; written with qdfevq below)
        List<(LiveBlob Blob, int Pos, byte[] JpKey)>? live = null;
        if (header.Layout != null && dfIdx >= 0 && header.Entries[dfIdx].Blobs != null)
            live = BuildLiveLayout(gameDir, header, rels, dfIdx, resStream, dataStart, onProgress, onLog);
        var livePlaced = new List<(int Pos, byte[] JpKey, long Size, uint Crc, long Offset)>();

        var records = new List<PatchedFileRecord>();
        var createdDirs = new List<string>();
        var createdDirSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var journal = new PatchJournal
        {
            Active = true,
            StartedAt = DateTimeOffset.Now.ToString("o"),
            GameRoot = gameDir,
            Files = records,
            CreatedDirs = createdDirs
        };
        SaveJournal(journal);

        (string Rel, List<int> SizeAt, List<int> CrcAt, long Size, uint Crc, long SrcSize, uint SrcCrc)? manifestFix = null;
        (CameraModFix Fix, uint BlobCrc, uint FileCrc)? cameraFix = null;
        (long Shift, long Size, uint Crc)? h3yMerge = null;
        (string BasePath, long FinalLen, uint FinalCrc)? h3yInfo = null;
        for (int i = 0; i < total; i++)
        {
            var entry = header.Entries[i];
            var rel = rels[i];
            var dst = Path.Combine(gameDir, rel);
            var dstDir = Path.GetDirectoryName(dst)!;
            int pct = (int)((i + 1) * 100.0 / total);

            onProgress(pct, $"({i + 1}/{total}) {Path.GetFileName(rel)}");

            if (!Directory.Exists(dstDir))
            {
                var relDir = Path.GetRelativePath(gameDir, dstDir);
                var parts = relDir.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                var acc = gameDir;
                var accRel = "";
                foreach (var p in parts)
                {
                    acc = Path.Combine(acc, p);
                    accRel = string.IsNullOrEmpty(accRel) ? p : Path.Combine(accRel, p);
                    if (!Directory.Exists(acc))
                    {
                        Directory.CreateDirectory(acc);
                        if (createdDirSet.Add(accRel)) createdDirs.Add(accRel);
                    }
                }
            }

            bool existedBefore = File.Exists(dst);
            string backupSha = "";
            long backupSize = 0;
            string backupFile = "";

            if (existedBefore)
            {
                backupSize = new FileInfo(dst).Length;
                backupSha = ComputeSha256(dst);
                backupFile = Path.Combine(BackupDir, backupSha);
                if (!File.Exists(backupFile) || new FileInfo(backupFile).Length != backupSize)
                {
                    onLog($"สำรองไฟล์ JP: {Path.GetFileName(rel)}");
                    File.Copy(dst, backupFile, true);
                }
            }
            else
            {
                onLog($"เพิ่มไฟล์ม็อดใหม่: {Path.GetFileName(rel)}");
            }

            records.Add(new PatchedFileRecord
            {
                RelPath = rel,
                ExistedBefore = existedBefore,
                BackupSha256 = backupSha,
                BackupSize = backupSize,
                ModSha256 = entry.ModSha256,
                ModSize = entry.ModSize
            });
            SaveJournal(journal);

            bool allowDynamicSha = false;
            if (entry.Mode == "manifest_patch")
            {
                if (!existedBefore || string.IsNullOrEmpty(backupFile))
                    throw new FileNotFoundException($"ไม่พบไฟล์ manifest สำหรับแพตช์แบบ in-place: {rel}");

                var mfBytes = File.ReadAllBytes(backupFile);
                if (entry.Blobs is { Count: > 0 } && h3yInfo is { } hi)
                {
                    onLog($"กำลังอัปเดตตาราง manifest: {Path.GetFileName(rel)}...");
                    var skipped = PatchDefaultManifestByKey(mfBytes, entry, File.ReadAllBytes(hi.BasePath), hi.FinalLen, hi.FinalCrc, cameraFix?.BlobCrc, livePlaced);
                    if (skipped.RemoveAll(n => n.StartsWith("layout record ", StringComparison.Ordinal)) is > 0 and var lostLayout)
                        onLog($"ตาราง manifest เปลี่ยนระหว่างติดตั้ง — ข้าม layout {lostLayout} หน้า");
                    if (skipped.Count > 0)
                        onLog($"หน้าจอที่เกมเพิ่งแก้ {skipped.Count} จาก {entry.Blobs.Count} รายการใช้ layout ของเกมไปก่อน (ข้อความยังเป็นไทย บางช่องอาจล้นหรือถูกตัด) จนกว่าจะมีแพตช์รุ่นใหม่");
                    cameraFix = null; h3yMerge = null;
                }
                else
                {
                    onLog($"กำลังอัปเดตตาราง manifest แบบร่วมกับ CPDD: {Path.GetFileName(rel)}...");
                    var patchJson = DecompressBrotliSlice(resStream, dataStart + entry.PayloadOffset, entry.PayloadLen);
                    using var pdoc = JsonDocument.Parse(patchJson);
                    foreach (var item in pdoc.RootElement.EnumerateArray())
                    {
                        int off = item[0].GetInt32();
                        var patchData = Convert.FromBase64String(item[1].GetString()!);
                        if (off < 0 || off + patchData.Length > mfBytes.Length)
                            throw new InvalidDataException($"Manifest patch offset out of range: {off}");
                        Buffer.BlockCopy(patchData, 0, mfBytes, off, patchData.Length);
                    }
                }
                File.WriteAllBytes(dst, mfBytes);
                allowDynamicSha = true;
            }
            else if (entry.Mode == "md5_of_prev")
            {
                var prevPath = Path.Combine(gameDir, rels[i - 1]);
                var prevBytes = File.ReadAllBytes(prevPath);
                var md5Hex = Convert.ToHexString(MD5.HashData(prevBytes)).ToLowerInvariant();
                File.WriteAllBytes(dst, Encoding.ASCII.GetBytes(md5Hex));
                allowDynamicSha = true;
            }
            else if (entry.Mode == "delta")
            {
                if (!existedBefore || string.IsNullOrEmpty(backupFile))
                    throw new FileNotFoundException($"ไม่พบไฟล์ต้นฉบับ JP สำหรับแพตช์ส่วนต่าง: {rel}");

                bool isJp = string.IsNullOrEmpty(entry.JpSha256) || string.Equals(backupSha, entry.JpSha256, StringComparison.OrdinalIgnoreCase);
                if (entry.VstringMapLen > 0)
                {
                    // the string pool: by byte delta when it is the JP file the payload was built from, otherwise
                    // (a newer game build, or CPDD's optional mods changed its tables) Thai strings by JP text
                    var src = File.ReadAllBytes(backupFile);
                    byte[] th;
                    if (isJp)
                    {
                        onLog($"กำลังประกอบแพตช์ Delta: {Path.GetFileName(rel)}...");
                        th = ApplyDeltaEntry(entry, src, resStream, dataStart);
                    }
                    else
                    {
                        bool cpddPool = IsCpddVersion(gameDir, dst);
                        if (string.IsNullOrEmpty(entry.JpPadB64) || string.IsNullOrEmpty(entry.VstringHeaderSha256) || src.Length < 0x1018 ||
                            !string.Equals(Convert.ToHexString(SHA256.HashData(src.AsSpan(0, 0x1018))), entry.VstringHeaderSha256, StringComparison.OrdinalIgnoreCase))
                            throw new InvalidOperationException(cpddPool
                                ? $"ม็อดของ CPDD แก้ไฟล์ {Path.GetFileName(rel)} อยู่ ซึ่งแพตช์ไทยต้องใช้ไฟล์นี้ฉบับต้นฉบับ\nเปิด CPDD แล้วถอนม็อดที่แก้ไฟล์นี้ (หรือ Remove all mods) ก่อน จึงติดตั้งภาษาไทยได้"
                                : $"ไฟล์ต้นฉบับ JP ไม่ตรงกับเวอร์ชันที่รองรับ ({Path.GetFileName(rel)})\nหากเกมมีการอัปเดตหรือลงม็อดอื่นอยู่ กรุณาคืนค่าภาษาญี่ปุ่นหรือซ่อมแซมไฟล์เกมก่อน");
                        onLog(cpddPool
                            ? $"ม็อดของ CPDD แก้ {Path.GetFileName(rel)} อยู่ — ใส่ข้อความไทยลงในไฟล์ของ CPDD (ม็อดยังทำงานต่อ)"
                            : $"ไฟล์ข้อความของเกม ({Path.GetFileName(rel)}) ไม่ใช่รุ่นที่แพตช์สร้างจาก — ใส่ข้อความไทยตามข้อความญี่ปุ่นที่ตรงกัน");
                        var map = ReadVstringMap(DecompressBrotliSlice(resStream, dataStart + entry.VstringMapOffset, entry.VstringMapLen));
                        th = RemapVstring(src, Convert.FromBase64String(entry.JpPadB64), map, out int replaced)
                             ?? throw new InvalidOperationException($"โครงสร้างไฟล์ {Path.GetFileName(rel)} ไม่ตรงกับที่แพตช์ไทยรู้จัก — ต้องรอแพตช์รุ่นใหม่");
                        onLog($"ใส่ข้อความไทย {replaced:N0} บรรทัด");
                        allowDynamicSha = true;
                    }
                    File.WriteAllBytes(dst, th);
                    if (!string.IsNullOrEmpty(entry.VstringManifestRel))
                    {
                        var rbRel = ResolveManifestRel(gameDir, entry.VstringManifestRel);
                        var pos = PoolPositions(File.ReadAllBytes(Path.Combine(gameDir, rbRel)), src.LongLength, Crc32(src))
                                  ?? throw new InvalidOperationException($"ตาราง {Path.GetFileName(rbRel)} ของเกมไม่ได้ระบุไฟล์ข้อความ {Path.GetFileName(rel)} — ต้องรอแพตช์รุ่นใหม่");
                        manifestFix = (rbRel, pos.SizeAt, pos.CrcAt, th.LongLength, Crc32(th), src.LongLength, Crc32(src));
                    }
                }
                else if (isJp)
                {
                    onLog($"กำลังประกอบแพตช์ Delta: {Path.GetFileName(rel)}...");
                    File.WriteAllBytes(dst, ApplyDeltaEntry(entry, File.ReadAllBytes(backupFile), resStream, dataStart));
                }
                else if (manifestFix is { } poolMf && string.Equals(poolMf.Rel, rel, StringComparison.OrdinalIgnoreCase))
                {
                    // the raw_base manifest of a newer game build, or the one CPDD's mods changed: the Thai manifest
                    // differs from it only where it lists the pool, so start from it; the block below writes those
                    File.Copy(backupFile, dst, true);
                    onLog(IsCpddVersion(gameDir, dst)
                        ? $"CPDD แก้ {Path.GetFileName(rel)} อยู่ — ใช้ไฟล์ของ CPDD แล้วใส่ขนาดและ CRC ของข้อความไทย"
                        : $"ใช้ตาราง {Path.GetFileName(rel)} ของเกม แล้วใส่ขนาดและ CRC ของข้อความไทย");
                    allowDynamicSha = true;
                }
                else
                {
                    if (IsCpddVersion(gameDir, dst))
                        throw new InvalidOperationException(
                            $"ม็อดของ CPDD แก้ไฟล์ {Path.GetFileName(rel)} อยู่ ซึ่งแพตช์ไทยต้องใช้ไฟล์นี้ฉบับต้นฉบับ\n" +
                            "เปิด CPDD แล้วถอนม็อดที่แก้ไฟล์นี้ (หรือ Remove all mods) ก่อน จึงติดตั้งภาษาไทยได้");
                    throw new InvalidOperationException(
                        $"ไฟล์ต้นฉบับ JP ไม่ตรงกับเวอร์ชันที่รองรับ ({Path.GetFileName(rel)})\n" +
                        $"หากเกมมีการอัปเดตหรือลงม็อดอื่นอยู่ กรุณาคืนค่าภาษาญี่ปุ่นหรือซ่อมแซมไฟล์เกมก่อน");
                }

                if (manifestFix is { } mf && string.Equals(mf.Rel, rel, StringComparison.OrdinalIgnoreCase))
                {
                    File.WriteAllBytes(dst, WritePoolEntry(File.ReadAllBytes(dst), mf.SizeAt, mf.CrcAt, mf.Size, mf.Crc));
                    allowDynamicSha = true;
                    manifestFix = null;
                }
            }
            else
            {
                var fullBytes = EntryBytes(resStream, dataStart, entry);
                long shift = 0;
                if (entry.AppendBaseLen > 0 && existedBefore && !string.IsNullOrEmpty(entry.AppendBaseSha256) &&
                    !string.Equals(backupSha, entry.AppendBaseSha256, StringComparison.OrdinalIgnoreCase))
                {
                    // not the JP file the payload was built from: CPDD's English Graphic Replacement rewrote it, or a
                    // newer game build changed it (then the game's default manifest lists it). Keep it, append our part.
                    bool cpddH3y = IsCpddVersion(gameDir, dst);
                    if (!cpddH3y && !(dfIdx >= 0 && ManifestListsFile(Path.Combine(gameDir, rels[dfIdx]), backupFile)))
                        throw new InvalidOperationException(
                            $"ไฟล์ {Path.GetFileName(rel)} ไม่ใช่ต้นฉบับของเกมและไม่ใช่ฉบับที่ CPDD บันทึกไว้\n" +
                            "หากเกมมีการอัปเดตหรือลงม็อดอื่นอยู่ กรุณาคืนค่าภาษาญี่ปุ่นหรือซ่อมแซมไฟล์เกมก่อน");
                    fullBytes = AppendOntoBase(fullBytes, File.ReadAllBytes(backupFile), entry.AppendBaseLen, out shift);
                    onLog(cpddH3y
                        ? $"CPDD แก้ {Path.GetFileName(rel)} อยู่ (เช่น English Graphic Replacement) — ต่อส่วนของแพตช์ไทยท้ายไฟล์ของ CPDD"
                        : $"เกมอัปเดตไฟล์ {Path.GetFileName(rel)} — ต่อส่วนของแพตช์ไทยท้ายไฟล์ใหม่ของเกม");
                    allowDynamicSha = true;
                }
                if (entry.AppendBaseLen > 0 && live is { Count: > 0 })
                {
                    // the layout prefabs edited for this game go after our part of qdfevq
                    var withLive = new MemoryStream(fullBytes.Length + live.Sum(b => b.Blob.Bytes.Length));
                    withLive.Write(fullBytes);
                    foreach (var (b, pos, jpKey) in live)
                    {
                        livePlaced.Add((pos, jpKey, b.Bytes.LongLength, Crc32(b.Bytes), withLive.Length));
                        withLive.Write(b.Bytes);
                    }
                    fullBytes = withLive.ToArray();
                    allowDynamicSha = true;
                }
                File.WriteAllBytes(dst, fullBytes);
                if (entry.CameraModFix != null && ApplyCpddCameraMods(dst, entry.CameraModFix, onLog, shift) is { } crcs)
                {
                    cameraFix = (entry.CameraModFix, crcs.BlobCrc, crcs.FileCrc);
                    allowDynamicSha = true;
                }
                if (entry.AppendBaseLen > 0)
                {
                    var finalBytes = File.ReadAllBytes(dst);
                    h3yInfo = (backupFile, finalBytes.LongLength, Crc32(finalBytes));
                    if (allowDynamicSha) h3yMerge = (shift, finalBytes.LongLength, Crc32(finalBytes));
                }
            }

            if (entry.Mode == "manifest_patch" && (cameraFix != null || h3yMerge != null))
            {
                var mfb = File.ReadAllBytes(dst);
                FixDefaultManifest(mfb, entry, h3yMerge, cameraFix);
                File.WriteAllBytes(dst, mfb);
                cameraFix = null; h3yMerge = null;
            }

            var verifySha = ComputeSha256(dst);
            if (allowDynamicSha)
            {
                records[^1].ModSha256 = verifySha;
                records[^1].ModSize = new FileInfo(dst).Length;
                SaveJournal(journal);
            }
            else if (!string.Equals(verifySha, entry.ModSha256, StringComparison.OrdinalIgnoreCase))
                throw new IOException($"ตรวจสอบ SHA-256 ไม่ผ่านหลังประกอบไฟล์: {rel}");
        }

        SaveState(new PatchState
        {
            Schema = 1,
            Applied = true,
            AppliedAt = DateTimeOffset.Now.ToString("o"),
            GameRoot = gameDir,
            ModSource = EmbeddedSourceToken,
            PayloadId = header.PayloadId,
            PayloadLabel = header.BuildLabel,
            Files = records,
            CreatedDirs = createdDirs
        });
        ClearJournal();
        var bundleDir = Path.Combine(gameDir, "AzurPromiliaJP_Data", ".res", "default_package", "BundleFiles");
        if (Directory.Exists(bundleDir) && Directory.GetFiles(bundleDir, "cpdda584*").Length > 0)
            onLog("พบฟอนต์จาก Change Font ของ CPDD — ระหว่างที่ติดตั้งภาษาไทย ข้อความจะใช้ฟอนต์ไทยของแพตช์นี้ทับไว้ชั่วคราว");
        InstallFullTextHotfix(gameDir, onLog);

        onProgress(100, "ติดตั้งภาษาไทยเสร็จสมบูรณ์!");
        onLog($"ติดตั้งภาษาไทยสำเร็จครบ {records.Count} ไฟล์จากแพตช์ในตัวแอป (SHA-256 Verified)");
    }

    /// <summary>Where a newer layout_rules.json is published; null/empty turns the download off (test hooks).</summary>
    internal static string? LayoutRulesUrl =
        $"https://raw.githubusercontent.com/{UpdateService.RepoOwner}/{UpdateService.RepoName}/main/layout_rules.json";

    /// <summary>The layout rules for this install: a layout_rules.json next to the app (hand edits) wins; otherwise
    /// the newer of the copy in the payload and the one published on GitHub (fetched now, kept for offline use).</summary>
    internal (LayoutRules Rules, byte[] Bytes, string Source)? ResolveLayoutRules(Stream res, long dataStart, EmbeddedPayloadHeader header, Action<string> onLog)
    {
        var local = Path.Combine(AppContext.BaseDirectory, "layout_rules.json");
        if (File.Exists(local))
        {
            var b = File.ReadAllBytes(local);
            if (LayoutRules.TryParse(b, out var err) is { } r) return (r, b, $"ไฟล์ข้างแอป ({r.Version})");
            onLog($"layout_rules.json ข้างแอปอ่านไม่ได้ ({err}) — ใช้ชุดที่มากับแพตช์แทน");
        }
        (LayoutRules, byte[], string)? best = null;
        if (header.Layout is { } lb)
        {
            var b = DecompressBrotliSlice(res, dataStart + lb.PayloadOffset, lb.PayloadLen);
            if (string.Equals(Convert.ToHexString(SHA256.HashData(b)), lb.Sha256, StringComparison.OrdinalIgnoreCase) &&
                LayoutRules.TryParse(b, out _) is { } r)
                best = (r, b, $"ชุดที่มากับแพตช์ ({r.Version})");
        }
        var cached = Path.Combine(AppDataDir, "layout_rules.json");
        if (!string.IsNullOrEmpty(LayoutRulesUrl))
        {
            try
            {
                using var http = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromSeconds(8) };
                http.DefaultRequestHeaders.UserAgent.ParseAdd($"AzurPromiliaThaiPatcher/{UpdateService.GetCurrentVersionString()}");
                var b = http.GetByteArrayAsync(LayoutRulesUrl).GetAwaiter().GetResult();
                if (LayoutRules.TryParse(b, out _) != null) File.WriteAllBytes(cached, b);
            }
            catch (Exception e) when (e is System.Net.Http.HttpRequestException or TaskCanceledException or IOException) { }
        }
        if (File.Exists(cached) && LayoutRules.TryParse(File.ReadAllBytes(cached), out _) is { } dl &&
            (best == null || string.CompareOrdinal(dl.Version, best.Value.Item1.Version) > 0))
            best = (dl, File.ReadAllBytes(cached), $"ชุดล่าสุดจาก GitHub ({dl.Version})");
        return best;
    }

    /// <summary>Edits the layout prefabs found in this game with the layout rules (reads the game only). A failure here
    /// leaves the game's own layout in place and the rest of the install goes on.</summary>
    private List<(LiveBlob Blob, int Pos, byte[] JpKey)>? BuildLiveLayout(string gameDir, EmbeddedPayloadHeader header, List<string> rels, int dfIdx,
        Stream res, long dataStart, Action<int, string> onProgress, Action<string> onLog)
    {
        try
        {
            var rr = ResolveLayoutRules(res, dataStart, header, onLog);
            if (rr == null) { onLog("ไม่พบชุดกฎ layout — หน้าจอใช้ layout ของเกม"); return null; }
            onLog($"กฎ layout: {rr.Value.Source} · {rr.Value.Rules.Prefabs.Count} หน้า {rr.Value.Rules.Layout.Count} กล่อง");
            int poolIdx = header.Entries.FindIndex(e => e.VstringMapLen > 0 && !string.IsNullOrEmpty(e.JpPadB64));
            if (poolIdx < 0) return null;
            var mf = DefaultManifest.Parse(File.ReadAllBytes(Path.Combine(gameDir, rels[dfIdx])));
            var pool = new StringPool(File.ReadAllBytes(Path.Combine(gameDir, rels[poolIdx])), Convert.FromBase64String(header.Entries[poolIdx].JpPadB64!));
            var src = new GameBundleSource(mf, gameDir);
            var cpddMemo = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            bool Foreign(int rec)
            {
                var f = src.FileOf(rec);
                if (f == null) return false;
                if (!cpddMemo.TryGetValue(f, out var v)) cpddMemo[f] = v = IsCpddVersion(gameDir, f);
                return v;
            }
            var blobs = LayoutLive.Build(mf, pool, src, rr.Value.Rules, rr.Value.Bytes, Path.Combine(AppDataDir, "layout_cache"), Foreign, onLog,
                (d, t) => onProgress(0, $"จัด layout ภาษาไทย {d}/{t}"));
            LayoutLive.PruneCache(Path.Combine(AppDataDir, "layout_cache"));
            return blobs.Select(b => (b, mf.RecordPos(b.Record), mf.RecKey(b.Record))).ToList();
        }
        catch (Exception e) when (e is IOException or InvalidDataException or UnauthorizedAccessException or JsonException or FormatException)
        {
            onLog($"จัด layout ภาษาไทยไม่สำเร็จ ({e.Message}) — หน้าจอใช้ layout ของเกม ข้อความยังเป็นไทย");
            return null;
        }
    }

    /// <summary>Test hook (--layout-test): finds every layout prefab of the rules in a game manifest and, with an output
    /// folder, writes each edited sub-bundle there. keyBlobs: extra sub-bundles by key "size_crc" (an older build's
    /// bundles that the current game folder no longer has), looked up through currentManifest.</summary>
    public static string LayoutForTest(string gameDir, string manifestPath, string poolPath, string rulesPath, string? outDir,
        string? keyBlobsDir, string? currentManifestPath, string? itemsPath)
    {
        using var res = OpenPayloadStream() ?? throw new InvalidOperationException("Missing ThaiPatchPayload.bin");
        var (header, _) = ReadEmbeddedHeader(res);
        var pad = Convert.FromBase64String(header.Entries.First(e => e.VstringMapLen > 0).JpPadB64!);
        var sw = Stopwatch.StartNew();
        var mf = DefaultManifest.Parse(File.ReadAllBytes(manifestPath));
        var pool = new StringPool(File.ReadAllBytes(poolPath), pad);
        var rulesBytes = File.ReadAllBytes(rulesPath);
        var rules = LayoutRules.TryParse(rulesBytes, out var err) ?? throw new InvalidDataException("rules: " + err);
        var sb = new StringBuilder();
        sb.AppendLine($"manifest build {mf.Build}: {mf.AssetCount} assets, {mf.RecordCount} bundle records (parsed in {sw.ElapsedMilliseconds} ms)");
        Func<int, List<string>?> nodesOf;
        GameBundleSource? gsrc = null;
        if (keyBlobsDir != null)
        {
            // old build: a record's bytes by its key, from the current game (same key) or the given folder
            var cur = DefaultManifest.Parse(File.ReadAllBytes(currentManifestPath!));
            var csrc = new GameBundleSource(cur, gameDir);
            var byKey = new Dictionary<string, int>();
            for (int i = 0; i < cur.RecordCount; i++) byKey.TryAdd(Convert.ToHexString(cur.RecKey(i)), i);
            nodesOf = r =>
            {
                var k = Convert.ToHexString(mf.RecKey(r));
                if (byKey.TryGetValue(k, out var ci)) return csrc.NodesOf(ci);
                var f = Path.Combine(keyBlobsDir, $"{mf.RecSize(r)}_{mf.RecCrc(r):x8}.bin");
                return File.Exists(f) ? UnityFs.NodeNames(File.ReadAllBytes(f)) : null;
            };
        }
        else { gsrc = new GameBundleSource(mf, gameDir); nodesOf = gsrc.NodesOf; }

        // items: [{"bundle","path","gt"}] to check (default: the rules' prefabs)
        var items = itemsPath != null
            ? JsonDocument.Parse(File.ReadAllBytes(itemsPath)).RootElement.EnumerateArray()
                .Select(x => (Bundle: x.GetProperty("bundle").GetString()!, Path: x.GetProperty("path").GetString()!, Gt: x.GetProperty("gt").GetInt32())).ToList()
            : rules.Prefabs.Select(p => (Bundle: p.BundleName, p.Path, Gt: -1)).ToList();
        sw.Restart();
        var rows = mf.FindAssets(pool, items.Select(i => i.Path));
        sb.AppendLine($"asset rows found {rows.Count}/{items.Select(i => i.Path).Distinct(StringComparer.OrdinalIgnoreCase).Count()} in {sw.ElapsedMilliseconds} ms");
        sw.Restart();
        int ok = 0, tableOk = 0, located = 0; long probes = 0;
        foreach (var it in items)
        {
            int start = rows.TryGetValue(it.Path, out var row) ? (int)mf.AssetBundleNumber(row) - 1 : -1;
            int? rec = start < 0 ? null : mf.Locate(start, DefaultManifest.CabOf(it.Bundle), r => { probes++; return nodesOf(r); });
            if (rec != null) located++;
            if (rec != null && gsrc != null && gsrc.FileOf(rec.Value) is { } fileOfRec) sb.AppendLine($"  FILE {fileOfRec}");
            if (start == it.Gt) tableOk++;
            if (it.Gt < 0 || rec == it.Gt) ok++;
            else sb.AppendLine($"  MISMATCH {it.Bundle}: located {rec?.ToString() ?? "-"} table {start} expected {it.Gt}");
        }
        sb.AppendLine($"located {located}/{items.Count}, equal to expected {ok}/{items.Count} (asset table alone: {tableOk}/{items.Count}), {probes} bundle headers read, {sw.ElapsedMilliseconds} ms");
        if (outDir != null && gsrc != null)
        {
            Directory.CreateDirectory(outDir);
            sw.Restart();
            var log = new List<string>();
            var blobs = LayoutLive.Build(mf, pool, gsrc, rules, rulesBytes, null, null, log.Add);
            foreach (var b in blobs) File.WriteAllBytes(Path.Combine(outDir, b.Name + ".bundle"), b.Bytes);
            File.WriteAllText(Path.Combine(outDir, "changed.json"), JsonSerializer.Serialize(blobs.ToDictionary(b => b.Name, b => b.Changed)));
            sb.AppendLine($"edited {blobs.Count} sub-bundles in {sw.ElapsedMilliseconds} ms");
            foreach (var l in log) sb.AppendLine(l);
        }
        return sb.ToString();
    }

    internal static string? HotfixDirOverride;   // test hooks only

    private static string GetHotfixDir() => HotfixDirOverride ??
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "AppData", "LocalLow", "YostarJP", "AzurPromiliaJP", "CodeRes", "HybridCLR", "HotfixDlls");

    private static byte[]? ReadEmbeddedBytes(string resourceName)
    {
        using var s = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
        if (s == null) return null;
        using var ms = new MemoryStream();
        s.CopyTo(ms);
        return ms.ToArray();
    }

    private static void InstallFullTextHotfix(string gameDir, Action<string> onLog)
    {
        var dllBytes = ReadEmbeddedBytes(HotfixDllResourceName);
        var xmlBytes = ReadEmbeddedBytes(HotfixManifestResourceName);
        if (dllBytes == null || xmlBytes == null) return;

        var gameAsm = Path.Combine(gameDir, "GameAssembly.dll");
        if (!File.Exists(gameAsm)) return;
        var asmSha = ComputeSha256(gameAsm);
        if (!string.Equals(asmSha, HotfixGameAssemblySha256, StringComparison.OrdinalIgnoreCase))
        {
            RemoveFullTextHotfix(onLog); // ours from an earlier game build must not load into this one
            onLog("ข้ามการแสดงชื่อเควสต์เต็ม: เกมเวอร์ชันนี้ยังไม่ได้ตรวจสอบ (ชื่อเควสต์ยาวอาจถูกตัดเป็น …)");
            return;
        }

        var dir = GetHotfixDir();
        Directory.CreateDirectory(dir);
        var dllPath = Path.Combine(dir, "Assembly-CSharp.dll");
        var xmlPath = Path.Combine(dir, "hotfix_manifest.xml");
        var ownDllSha = Convert.ToHexString(SHA256.HashData(dllBytes)).ToLowerInvariant();
        var ownXmlSha = Convert.ToHexString(SHA256.HashData(xmlBytes)).ToLowerInvariant();
        bool foreignDll = File.Exists(dllPath) && !string.Equals(ComputeSha256(dllPath), ownDllSha, StringComparison.OrdinalIgnoreCase);
        bool foreignXml = File.Exists(xmlPath) && !string.Equals(ComputeSha256(xmlPath), ownXmlSha, StringComparison.OrdinalIgnoreCase);
        if (foreignDll || foreignXml)
        {
            // CPDD ships hotfix DLLs with and without its own full-text methods; its mods-only set has none
            bool foreignFullText = File.Exists(dllPath) && DllHasFullText(File.ReadAllBytes(dllPath));
            onLog(foreignFullText
                ? "มี hotfix ของเครื่องมืออื่นอยู่แล้ว (เช่น CPDD) ซึ่งแสดงชื่อเควสต์เต็มอยู่แล้ว — ไม่ทับไฟล์เดิม"
                : "ข้าม hotfix แสดงชื่อเควสต์เต็ม: มี hotfix ของเครื่องมืออื่นอยู่แล้ว (เช่นม็อดของ CPDD) ซึ่งไม่มีส่วนแสดงชื่อเต็ม " +
                  "ชื่อเควสต์และชื่อจุดโต้ตอบภาษาไทยที่ยาวจะถูกตัดเป็น … ตราบที่ไฟล์นั้นยังอยู่");
            return;
        }

        File.WriteAllBytes(dllPath, dllBytes);
        File.WriteAllBytes(xmlPath, xmlBytes);
        onLog("ติดตั้ง hotfix แสดงชื่อเควสต์และชื่อจุดโต้ตอบแบบเต็ม (ไม่ตัดเป็น …)");
    }

    private static bool DllHasFullText(byte[] dll)
    {
        static bool Has(byte[] b, string s) => b.AsSpan().IndexOf(Encoding.ASCII.GetBytes(s)) >= 0;
        return Has(dll, "ClampInteractText") && Has(dll, "TruncateText");
    }

    private static void RemoveFullTextHotfix(Action<string> onLog)
    {
        var dllBytes = ReadEmbeddedBytes(HotfixDllResourceName);
        var xmlBytes = ReadEmbeddedBytes(HotfixManifestResourceName);
        if (dllBytes == null || xmlBytes == null) return;

        var dir = GetHotfixDir();
        var dllPath = Path.Combine(dir, "Assembly-CSharp.dll");
        var xmlPath = Path.Combine(dir, "hotfix_manifest.xml");
        var ownDllSha = Convert.ToHexString(SHA256.HashData(dllBytes)).ToLowerInvariant();
        var ownXmlSha = Convert.ToHexString(SHA256.HashData(xmlBytes)).ToLowerInvariant();

        bool removed = false;
        if (File.Exists(dllPath) && string.Equals(ComputeSha256(dllPath), ownDllSha, StringComparison.OrdinalIgnoreCase))
        {
            File.Delete(dllPath);
            removed = true;
        }
        if (File.Exists(xmlPath) && string.Equals(ComputeSha256(xmlPath), ownXmlSha, StringComparison.OrdinalIgnoreCase))
        {
            File.Delete(xmlPath);
            removed = true;
        }
        if (removed) onLog("ลบ hotfix แสดงชื่อเควสต์เต็มเรียบร้อยแล้ว");
    }

    public static string VerifyEmbeddedPayloadInMemory(string jpGameRoot)
    {
        using var resStream = OpenPayloadStream()
                              ?? throw new InvalidOperationException("Missing ThaiPatchPayload.bin next to AzurPromiliaThaiPatcher.exe");
        var (header, dataStart) = ReadEmbeddedHeader(resStream);
        var sb = new StringBuilder();
        sb.AppendLine($"Build: {header.BuildLabel} | Entries: {header.Entries.Count}");
        int passed = 0;
        byte[]? prevOut = null;
        foreach (var entry in header.Entries)
        {
            byte[] outBytes;
            if (entry.Mode == "manifest_patch")
            {
                var jpPath = Path.Combine(jpGameRoot, entry.RelPath);
                if (!File.Exists(jpPath))
                    throw new FileNotFoundException($"Missing JP file: {jpPath}");
                outBytes = File.ReadAllBytes(jpPath);
                var patchJson = DecompressBrotliSlice(resStream, dataStart + entry.PayloadOffset, entry.PayloadLen);
                using var pdoc = JsonDocument.Parse(patchJson);
                foreach (var item in pdoc.RootElement.EnumerateArray())
                {
                    int off = item[0].GetInt32();
                    var patchData = Convert.FromBase64String(item[1].GetString()!);
                    Buffer.BlockCopy(patchData, 0, outBytes, off, patchData.Length);
                }
            }
            else if (entry.Mode == "md5_of_prev")
            {
                var md5Hex = Convert.ToHexString(MD5.HashData(prevOut!)).ToLowerInvariant();
                outBytes = Encoding.ASCII.GetBytes(md5Hex);
            }
            else if (entry.Mode == "delta")
            {
                var jpPath = Path.Combine(jpGameRoot, entry.RelPath);
                if (!File.Exists(jpPath))
                    throw new FileNotFoundException($"Missing JP file: {jpPath}");
                var jpBytes = File.ReadAllBytes(jpPath);
                var jpSha = Convert.ToHexString(SHA256.HashData(jpBytes)).ToLowerInvariant();
                if (!string.IsNullOrEmpty(entry.JpSha256) && !string.Equals(jpSha, entry.JpSha256, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException($"JP SHA mismatch for {entry.RelPath}: {jpSha} != {entry.JpSha256}");
                if (entry.PayloadLen == 0 && entry.VstringMapLen > 0)
                    outBytes = ApplyDeltaEntry(entry, jpBytes, resStream, dataStart);   // split packs: by the string map
                else
                {
                    if (!string.IsNullOrEmpty(entry.JpPadB64))
                        XorRPayloadInPlace(jpBytes, Convert.FromBase64String(entry.JpPadB64));
                    var ops = DecompressBrotliSlice(resStream, dataStart + entry.PayloadOffset, entry.PayloadLen);
                    outBytes = ApplyDeltaOps(jpBytes, ops, entry.ModSize);
                    if (!string.IsNullOrEmpty(entry.ThPadB64))
                        XorRPayloadInPlace(outBytes, Convert.FromBase64String(entry.ThPadB64));
                }
            }
            else
            {
                outBytes = EntryBytes(resStream, dataStart, entry);
            }
            prevOut = outBytes;
            var sha = Convert.ToHexString(SHA256.HashData(outBytes)).ToLowerInvariant();
            if (entry.Mode is not ("manifest_patch" or "md5_of_prev") &&
                (!string.Equals(sha, entry.ModSha256, StringComparison.OrdinalIgnoreCase) || outBytes.LongLength != entry.ModSize))
                throw new InvalidDataException($"VERIFY FAILED on {entry.RelPath}: sha={sha} expected={entry.ModSha256} len={outBytes.LongLength} expectedLen={entry.ModSize}");
            passed++;
            sb.AppendLine($"  [PASS] {entry.Mode,-14} {Path.GetFileName(entry.RelPath),-44} {outBytes.LongLength,12:N0} bytes sha256={sha[..16]}...");
            if (entry.CameraModFix is { } cmf)
            {
                foreach (var f in cmf.Fields)
                    if (BitConverter.ToSingle(outBytes, (int)f.At) != (float)f.Jp)
                        throw new InvalidDataException($"CAMERA FIELD {f.Key} at {f.At}: {BitConverter.ToSingle(outBytes, (int)f.At)} != {f.Jp}");
                sb.AppendLine($"  [PASS] camera_fields  {cmf.Fields.Count} CPDD camera floats located in our camera copy");
            }
            if (entry.VstringMapLen > 0)
            {
                // the path used on a pool CPDD's mods changed must give the same bytes as the delta on the JP pool
                var jpPool = File.ReadAllBytes(Path.Combine(jpGameRoot, entry.RelPath));
                var map = ReadVstringMap(DecompressBrotliSlice(resStream, dataStart + entry.VstringMapOffset, entry.VstringMapLen));
                var re = RemapVstring(jpPool, Convert.FromBase64String(entry.JpPadB64!), map, out int replaced)
                         ?? throw new InvalidDataException("VSTRING REMAP: pool layout not recognised");
                var reSha = Convert.ToHexString(SHA256.HashData(re)).ToLowerInvariant();
                if (!string.Equals(reSha, entry.ModSha256, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException($"VSTRING REMAP differs from delta: {reSha} != {entry.ModSha256}");
                if (!string.Equals(Convert.ToHexString(SHA256.HashData(jpPool.AsSpan(0, 0x1018))), entry.VstringHeaderSha256, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("VSTRING header sha mismatch");
                sb.AppendLine($"  [PASS] vstring_remap  {map.Count:N0} map entries, {replaced:N0} strings -> same bytes as delta");
            }
        }
        if (header.Layout is { } lb)
        {
            var lr = DecompressBrotliSlice(resStream, dataStart + lb.PayloadOffset, lb.PayloadLen);
            if (lr.LongLength != lb.Size || !string.Equals(Convert.ToHexString(SHA256.HashData(lr)), lb.Sha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("LAYOUT RULES sha/size mismatch");
            var rules = LayoutRules.TryParse(lr, out var lerr) ?? throw new InvalidDataException($"LAYOUT RULES unreadable: {lerr}");
            if (rules.Format != lb.Format || rules.Version != lb.Version) throw new InvalidDataException("LAYOUT RULES header/content version mismatch");
            var names = rules.Prefabs.Select(p => p.Name).ToHashSet(StringComparer.Ordinal);
            var orphan = rules.Layout.SelectMany(r => r.In).Where(n => !names.Contains(n)).Distinct().ToList();
            if (orphan.Count > 0) throw new InvalidDataException($"LAYOUT RULES name prefabs not in the list: {string.Join(", ", orphan.Take(5))}");
            sb.AppendLine($"  [PASS] layout_rules   {rules.Prefabs.Count} prefabs, {rules.Layout.Count} rules, {lr.Length:N0} bytes, version {rules.Version}");
        }
        else sb.AppendLine("  [WARN] layout_rules   none in this payload");
        if (header.News is { } nb)
        {
            var nw = DecompressBrotliSlice(resStream, dataStart + nb.PayloadOffset, nb.PayloadLen);
            if (!string.Equals(Convert.ToHexString(SHA256.HashData(nw)), nb.Sha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("NEWS CATALOG sha mismatch");
            var cat = JsonSerializer.Deserialize<NewsThaiCatalog>(nw, JsonOpts) ?? throw new InvalidDataException("NEWS CATALOG unreadable");
            sb.AppendLine($"  [PASS] news_catalog   {cat.Articles.Count} articles, {nw.Length:N0} bytes");
        }
        if (resStream is SplitPayloadStream spl)
            sb.AppendLine($"  [PASS] split_packs    {Path.GetFileName(spl.BasePath)} (base {header.Base!.BaseId[..12]}) + {Path.GetFileName(spl.TextPath)}");
        sb.AppendLine($"ALL {passed}/{header.Entries.Count} EMBEDDED ENTRIES VERIFIED BIT-EXACT!");
        return sb.ToString();
    }

    /// <summary>Test hook: writes our H3Y copy with CPDD's camera mods applied (reads CPDD's data, touches no game file).</summary>
    public string CameraModsForTest(string outPath)
    {
        using var resStream = OpenPayloadStream() ?? throw new InvalidOperationException("Missing ThaiPatchPayload.bin");
        var (header, dataStart) = ReadEmbeddedHeader(resStream);
        var entry = header.Entries.First(e => e.CameraModFix != null);
        File.WriteAllBytes(outPath, EntryBytes(resStream, dataStart, entry));
        var log = new StringBuilder();
        var r = ApplyCpddCameraMods(outPath, entry.CameraModFix!, l => log.AppendLine(l));
        return $"{log}result={(r is { } c ? $"blobCrc={c.BlobCrc:x8} fileCrc={c.FileCrc:x8}" : "none")} blob_offset={entry.CameraModFix!.BlobOffset} blob_len={entry.CameraModFix.BlobLen}";
    }

    /// <summary>Test hook: puts the Thai strings into any pool file (e.g. one CPDD's mods changed) and writes the result.</summary>
    public static string RemapPoolForTest(string inPool, string outPool)
    {
        using var resStream = OpenPayloadStream() ?? throw new InvalidOperationException("Missing ThaiPatchPayload.bin");
        var (header, dataStart) = ReadEmbeddedHeader(resStream);
        var entry = header.Entries.First(e => e.VstringMapLen > 0);
        var src = File.ReadAllBytes(inPool);
        var map = ReadVstringMap(DecompressBrotliSlice(resStream, dataStart + entry.VstringMapOffset, entry.VstringMapLen));
        var outBytes = RemapVstring(src, Convert.FromBase64String(entry.JpPadB64!), map, out int replaced)
                       ?? throw new InvalidDataException("pool layout not recognised");
        File.WriteAllBytes(outPool, outBytes);
        return $"replaced={replaced} size={outBytes.LongLength} crc={Crc32(outBytes):x8} sha256={Convert.ToHexString(SHA256.HashData(outBytes)).ToLowerInvariant()}";
    }

    /// <summary>Test hook: a raw_base manifest CPDD rewrote for its pool (simulated from the JP manifest) must be
    /// accepted and come out as the JP manifest with the Thai pool's size and CRC; the JP manifest must not pass
    /// the CPDD check.</summary>
    public static string CpddManifestForTest(string cpddPool, string jpManifest, string outManifest)
    {
        using var resStream = OpenPayloadStream() ?? throw new InvalidOperationException("Missing ThaiPatchPayload.bin");
        var (header, dataStart) = ReadEmbeddedHeader(resStream);
        var entry = header.Entries.First(e => e.VstringMapLen > 0);
        var sizeAt = entry.VstringManifestSizeAt!; var crcAt = entry.VstringManifestCrcAt!;
        var src = File.ReadAllBytes(cpddPool);
        var map = ReadVstringMap(DecompressBrotliSlice(resStream, dataStart + entry.VstringMapOffset, entry.VstringMapLen));
        var th = RemapVstring(src, Convert.FromBase64String(entry.JpPadB64!), map, out _) ?? throw new InvalidDataException("pool layout");
        var jp = File.ReadAllBytes(jpManifest);
        var tmp = outManifest + ".cpdd";
        File.WriteAllBytes(tmp, WritePoolEntry((byte[])jp.Clone(), sizeAt, crcAt, src.LongLength, Crc32(src)));
        bool jpPasses = ManifestListsPool(jpManifest, sizeAt, crcAt, src.LongLength, Crc32(src));
        bool cpddPasses = ManifestListsPool(tmp, sizeAt, crcAt, src.LongLength, Crc32(src));
        var result = WritePoolEntry(File.ReadAllBytes(tmp), sizeAt, crcAt, th.LongLength, Crc32(th));
        File.WriteAllBytes(outManifest, result);
        var fixedPos = new HashSet<int>();
        foreach (var a in sizeAt) for (int k = 0; k < 8; k++) fixedPos.Add(a + k);
        foreach (var a in crcAt) for (int k = 0; k < 4; k++) fixedPos.Add(a + k);
        int other = 0;
        for (int k = 0; k < jp.Length; k++) if (!fixedPos.Contains(k) && jp[k] != result[k]) other++;
        return $"jp_passes={jpPasses} cpdd_passes={cpddPasses} len_same={jp.Length == result.Length} other_bytes_changed={other} " +
               $"thai_size={BitConverter.ToInt64(result, sizeAt[0])}/{th.LongLength} thai_crc={BitConverter.ToUInt32(result, crcAt[0]):x8}/{Crc32(th):x8}";
    }

    public void RestoreJapanese(AppConfig cfg, Action<int, string> onProgress, Action<string> onLog)
    {
        if (IsGameRunning())
            throw new InvalidOperationException("เกม AzurPromiliaJP.exe กำลังทำงานอยู่ กรุณาปิดเกมก่อนคืนค่าภาษาญี่ปุ่น");

        var state = LoadState();
        if (state == null || !state.Applied)
        {
            onProgress(100, "เกมเป็นภาษาญี่ปุ่นต้นฉบับอยู่แล้ว");
            onLog("ไม่พบสถานะภาษาไทยที่ติดตั้งอยู่ (เกมเป็นภาษาญี่ปุ่นต้นฉบับอยู่แล้ว)");
            return;
        }

        var gameDir = NormPath(state.GameRoot);
        int total = Math.Max(1, state.Files.Count);
        onLog($"เริ่มคืนค่าภาษาญี่ปุ่นต้นฉบับ ({state.Files.Count} ไฟล์)...");

        for (int i = 0; i < state.Files.Count; i++)
        {
            var entry = state.Files[i];
            var dst = Path.Combine(gameDir, entry.RelPath);
            int pct = (int)((i + 1) * 100.0 / total);
            onProgress(pct, $"กำลังคืนค่า ({i + 1}/{total}) {Path.GetFileName(entry.RelPath)}");

            if (entry.ExistedBefore)
            {
                // a game update since the install removed or replaced this file: the game's version is the current one
                if (!File.Exists(dst))
                {
                    onLog($"เกมลบไฟล์นี้ไปแล้วตอนอัปเดต — ข้าม: {Path.GetFileName(entry.RelPath)}");
                    continue;
                }
                var curSha = ComputeSha256(dst);
                if (string.Equals(curSha, entry.BackupSha256, StringComparison.OrdinalIgnoreCase))
                {
                    onLog($"ไฟล์ตรงต้นฉบับ JP อยู่แล้ว: {Path.GetFileName(entry.RelPath)}");
                    continue;
                }
                if (!string.IsNullOrEmpty(entry.ModSha256) && !string.Equals(curSha, entry.ModSha256, StringComparison.OrdinalIgnoreCase))
                {
                    onLog($"เกมเปลี่ยนไฟล์นี้หลังติดตั้งภาษาไทย (อัปเดตเกมหรือซ่อมไฟล์) — ใช้ไฟล์ของเกม: {Path.GetFileName(entry.RelPath)}");
                    continue;
                }

                var backupFile = Path.Combine(BackupDir, entry.BackupSha256);
                if (!File.Exists(backupFile))
                    throw new FileNotFoundException($"ไม่พบไฟล์สำรองต้นฉบับสำหรับ: {entry.RelPath}");

                if (ComputeSha256(backupFile) != entry.BackupSha256)
                    throw new IOException($"ไฟล์สำรองต้นฉบับเสียหาย (SHA-256 ไม่ตรง): {entry.RelPath}");

                Directory.CreateDirectory(Path.GetDirectoryName(dst)!);
                File.Copy(backupFile, dst, true);

                if (ComputeSha256(dst) != entry.BackupSha256)
                    throw new IOException($"ตรวจสอบ SHA-256 หลังคืนค่าไม่ผ่าน: {entry.RelPath}");

                onLog($"คืนค่าไฟล์ JP: {Path.GetFileName(entry.RelPath)}");
            }
            else if (File.Exists(dst))
            {
                File.Delete(dst);
                onLog($"ลบไฟล์ที่ม็อดเพิ่ม: {Path.GetFileName(entry.RelPath)}");
            }
        }

        foreach (var relDir in state.CreatedDirs.OrderByDescending(d => d.Length))
        {
            var fullDir = Path.Combine(gameDir, relDir);
            if (Directory.Exists(fullDir) && !Directory.EnumerateFileSystemEntries(fullDir).Any())
            {
                Directory.Delete(fullDir);
                onLog($"ลบโฟลเดอร์ว่าง: {relDir}");
            }
        }

        state.Applied = false;
        state.RestoredAt = DateTimeOffset.Now.ToString("o");
        SaveState(state);
        RemoveFullTextHotfix(onLog);

        onProgress(100, "คืนค่าภาษาญี่ปุ่นต้นฉบับเรียบร้อย!");
        onLog("Japanese is restored — พร้อมอัปเดตเกมผ่าน Official Launcher โดยไม่ฟ้อง file corrupted แล้ว");
    }

    private void RemoveLegacyFontOnly(Action<int, string> onProgress, Action<string> onLog)
    {

        var state = LoadFontOnlyState();
        if (state == null || !state.Applied)
        {
            onProgress(100, "ยังไม่ได้ติดตั้งฟอนต์ไทยแบบ Font-only");
            onLog("ไม่พบฟอนต์ไทยแบบ Font-only ที่ติดตั้งอยู่");
            return;
        }

        var gameDir = NormPath(state.GameRoot);
        int total = Math.Max(1, state.Files.Count);
        onLog($"เริ่มถอนฟอนต์ไทยแบบ Font-only ({state.Files.Count} ไฟล์)...");

        for (int i = 0; i < state.Files.Count; i++)
        {
            var entry = state.Files[i];
            var dst = Path.Combine(gameDir, entry.RelPath);
            int pct = (int)((i + 1) * 100.0 / total);
            onProgress(pct, $"กำลังถอนฟอนต์ ({i + 1}/{total}) {Path.GetFileName(entry.RelPath)}");

            // Only undo files that still hold what the font-only install wrote; anything else was replaced since.
            if (!File.Exists(dst) ||
                !string.Equals(ComputeSha256(dst), entry.ModSha256, StringComparison.OrdinalIgnoreCase))
            {
                onLog($"ข้าม (ไฟล์ถูกเปลี่ยนไปแล้ว): {Path.GetFileName(entry.RelPath)}");
                continue;
            }
            if (entry.ExistedBefore)
            {
                var backupFile = Path.Combine(BackupDir, entry.BackupSha256);
                if (File.Exists(backupFile))
                {
                    File.Copy(backupFile, dst, true);
                    onLog($"คืนค่าไฟล์เดิม: {Path.GetFileName(entry.RelPath)}");
                }
            }
            else
            {
                File.Delete(dst);
                onLog($"ลบไฟล์ฟอนต์ไทย: {Path.GetFileName(entry.RelPath)}");
            }
        }

        foreach (var relDir in state.CreatedDirs.OrderByDescending(d => d.Length))
        {
            var fullDir = Path.Combine(gameDir, relDir);
            if (Directory.Exists(fullDir) && !Directory.EnumerateFileSystemEntries(fullDir).Any())
            {
                Directory.Delete(fullDir);
                onLog($"ลบโฟลเดอร์ว่าง: {relDir}");
            }
        }

        state.Applied = false;
        state.RestoredAt = DateTimeOffset.Now.ToString("o");
        SaveFontOnlyState(state);

        onProgress(100, "ถอนฟอนต์ไทยเรียบร้อย!");
        onLog("ถอนฟอนต์ไทยแบบ Font-only เรียบร้อยแล้ว");
    }

    public void RecoverInterruptedPatch(AppConfig cfg, Action<int, string> onProgress, Action<string> onLog)
    {
        if (IsGameRunning())
            throw new InvalidOperationException("เกม AzurPromiliaJP.exe กำลังทำงานอยู่ กรุณาปิดเกมก่อนกู้คืนแพตช์");

        var journal = LoadJournal();
        if (journal == null || !journal.Active)
        {
            onProgress(100, "ไม่พบแพตช์ที่ค้างกลางทาง");
            onLog("ไม่พบรายการแพตช์ที่ค้างกลางทาง");
            return;
        }

        var gameDir = NormPath(string.IsNullOrWhiteSpace(journal.GameRoot) ? cfg.GameRoot : journal.GameRoot);
        int total = Math.Max(1, journal.Files.Count);
        onLog($"เริ่มกู้คืนแพตช์ที่ค้างกลางทาง ({journal.Files.Count} รายการ)...");

        for (int i = 0; i < journal.Files.Count; i++)
        {
            var entry = journal.Files[i];
            var dst = Path.Combine(gameDir, entry.RelPath);
            int pct = (int)((i + 1) * 100.0 / total);
            onProgress(pct, $"กำลังกู้คืน ({i + 1}/{total}) {Path.GetFileName(entry.RelPath)}");

            if (entry.ExistedBefore && !string.IsNullOrEmpty(entry.BackupSha256))
            {
                if (File.Exists(dst))
                {
                    var curSha = ComputeSha256(dst);
                    if (string.Equals(curSha, entry.BackupSha256, StringComparison.OrdinalIgnoreCase))
                    {
                        onLog($"ไฟล์ตรงต้นฉบับอยู่แล้ว (ข้าม): {Path.GetFileName(entry.RelPath)}");
                        continue;
                    }
                }

                var backupFile = Path.Combine(BackupDir, entry.BackupSha256);
                if (!File.Exists(backupFile))
                    throw new FileNotFoundException($"[Recovery:Lookup] ไม่พบไฟล์สำรองสำหรับ {entry.RelPath} (expected {entry.BackupSha256[..12]}...)");
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(dst)!);
                    File.Copy(backupFile, dst, true);
                }
                catch (Exception ex)
                {
                    throw new IOException($"[Recovery:Copy] คืนค่า {entry.RelPath} ไม่สำเร็จ (0x{ex.HResult:X8}): {ex.Message}", ex);
                }
                var afterSha = ComputeSha256(dst);
                if (!string.Equals(afterSha, entry.BackupSha256, StringComparison.OrdinalIgnoreCase))
                    throw new IOException($"[Recovery:Verify] SHA-256 ไม่ตรงสำหรับ {entry.RelPath} (expected {entry.BackupSha256[..12]}..., actual {afterSha[..12]}...)");
                onLog($"กู้คืนไฟล์ต้นฉบับ: {Path.GetFileName(entry.RelPath)}");
            }
            else if (!entry.ExistedBefore && File.Exists(dst))
            {
                File.Delete(dst);
                onLog($"ลบไฟล์ที่ค้างจากการติดตั้ง: {Path.GetFileName(entry.RelPath)}");
            }
        }

        foreach (var relDir in journal.CreatedDirs.OrderByDescending(d => d.Length))
        {
            var fullDir = Path.Combine(gameDir, relDir);
            if (Directory.Exists(fullDir) && !Directory.EnumerateFileSystemEntries(fullDir).Any())
                Directory.Delete(fullDir);
        }

        ClearJournal();
        onProgress(100, "กู้คืนแพตช์ค้างเสร็จสมบูรณ์!");
        onLog("กู้คืนไฟล์เกมกลับสู่สภาพเดิมก่อนแพตช์ค้างเรียบร้อยแล้ว");
    }

    public (int Checked, int Ok, List<string> Issues) VerifyIntegrity(AppConfig cfg, Action<int, string> onProgress, Action<string> onLog)
    {
        var gameDir = NormPath(cfg.GameRoot);
        var issues = new List<string>();
        if (string.IsNullOrEmpty(gameDir) || !File.Exists(Path.Combine(gameDir, "AzurPromiliaJP.exe")))
        {
            issues.Add("ไม่พบโฟลเดอร์เกม AzurPromiliaJP.exe");
            return (0, 0, issues);
        }

        var state = LoadState();
        var fontState = LoadFontOnlyState();
        var targets = new List<(string Rel, string ExpectedSha, string Label)>();

        if (state is { Applied: true } && string.Equals(NormPath(state.GameRoot), gameDir, StringComparison.OrdinalIgnoreCase))
        {
            onLog($"เริ่มตรวจสอบ SHA-256 ไฟล์แพตช์ภาษาไทย ({state.Files.Count} ไฟล์)...");
            foreach (var f in state.Files)
                targets.Add((f.RelPath, f.ModSha256, "แพตช์ไทย"));
        }
        else if (fontState is { Applied: true } && string.Equals(NormPath(fontState.GameRoot), gameDir, StringComparison.OrdinalIgnoreCase))
        {
            onLog($"เริ่มตรวจสอบ SHA-256 ฟอนต์ไทยสำหรับ CPDD ({fontState.Files.Count} ไฟล์)...");
            foreach (var f in fontState.Files)
                targets.Add((f.RelPath, f.ModSha256, "ฟอนต์ไทย"));
        }
        else
        {
            var header = TryLoadEmbeddedHeader();
            if (header != null)
            {
                onLog($"เริ่มตรวจสอบ SHA-256 ไฟล์ต้นฉบับ JP ({header.BuildLabel})...");
                // on a game build newer than the payload, the string pool and manifests differ by design: install
                // adapts to them (payloads with manifest keys), so they are not damage
                var df = header.Entries.FirstOrDefault(x => x.Mode == "manifest_patch");
                bool newer = df?.Blobs != null && !string.Equals(ResolveManifestRel(gameDir, df.RelPath), df.RelPath, StringComparison.OrdinalIgnoreCase);
                int adapted = 0;
                foreach (var e in header.Entries.Where(x => !string.IsNullOrEmpty(x.JpSha256)))
                {
                    if (newer && (e.VstringMapLen > 0 || ManifestFileName.IsMatch(Path.GetFileName(e.RelPath)))) { adapted++; continue; }
                    targets.Add((e.RelPath, e.JpSha256!, "ต้นฉบับ JP"));
                }
                if (adapted > 0)
                    onLog($"เกมเป็น Build ใหม่กว่าแพตช์ — ไม่เทียบ SHA-256 ของ {adapted} ไฟล์ (ไฟล์ข้อความและตาราง manifest) เพราะปุ่มติดตั้งปรับตามเกมรุ่นนี้เอง");
            }
        }

        int ok = 0, cpddOk = 0;
        int total = Math.Max(1, targets.Count);
        CpddStatus? cpdd = null;
        for (int i = 0; i < targets.Count; i++)
        {
            var (rel, expectedSha, label) = targets[i];
            int pct = (int)((i + 1) * 100.0 / total);
            onProgress(pct, $"ตรวจ SHA-256 ({i + 1}/{targets.Count}) {Path.GetFileName(rel)}");

            var full = Path.Combine(gameDir, rel);
            if (!File.Exists(full))
            {
                issues.Add($"ไม่พบไฟล์ ({label}): {Path.GetFileName(rel)}");
                continue;
            }
            var actual = ComputeSha256(full);
            if (string.Equals(actual, expectedSha, StringComparison.OrdinalIgnoreCase))
            {
                ok++;
            }
            else
            {
                // A file CPDD's mods changed holds the bytes CPDD recorded for it: that is expected, not damage.
                cpdd ??= GetCpddStatus(gameDir, checkFiles: true);
                if (cpdd.ModifiedFiles.Contains(NormPath(full), StringComparer.OrdinalIgnoreCase))
                {
                    ok++; cpddOk++;
                    onLog($"{Path.GetFileName(rel)}: ม็อดของ CPDD แก้ไฟล์นี้อยู่ (SHA-256 ตรงกับที่ CPDD บันทึกไว้)");
                }
                else if (IsCpddVersion(gameDir, full))
                {
                    ok++; cpddOk++;
                    onLog($"{Path.GetFileName(rel)}: เป็นฉบับที่ CPDD แก้ (SHA-256 ตรงกับไฟล์ในที่เก็บสำรองของ CPDD) แต่ CPDD ไม่ได้บันทึกว่าแก้อยู่ — ปุ่มติดตั้งภาษาไทยใช้ไฟล์นี้ได้");
                }
                else
                    issues.Add($"SHA-256 ไม่ตรง ({label}): {Path.GetFileName(rel)}");
            }
        }

        onProgress(100, issues.Count == 0 ? "ตรวจสอบ SHA-256 ผ่านทั้งหมด" : $"พบข้อผิดพลาด {issues.Count} รายการ");
        if (issues.Count == 0)
            onLog(cpddOk > 0
                ? $"ตรวจสอบ SHA-256 ผ่านครบ {ok}/{targets.Count} ไฟล์ ({cpddOk} ไฟล์เป็นเวอร์ชันที่ม็อดของ CPDD แก้)"
                : $"ตรวจสอบ SHA-256 ผ่านครบ {ok}/{targets.Count} ไฟล์ 100%");
        else
            onLog($"ตรวจสอบ SHA-256 พบปัญหา {issues.Count} รายการ: {string.Join(", ", issues)}");

        return (targets.Count, ok, issues);
    }

    // ---- Leftovers from patcher builds that shipped optional mods ----
    // Those builds edited boot.config, the TAA registry values and (font-only) static_package.
    // This build no longer offers them; it only puts back what they changed.
    private static readonly string[] LegacyBootKeys =
    {
        "d3d11-runtime-async-shader",
        "d3d11-runtime-async-shader-wait-budget-ms",
        "gc-max-time-slice",
        "hdr-display-enabled",
    };

    private const string YostarRegSubKey = @"Software\YostarJP\AzurPromiliaJP";
    private static readonly byte[] TaaOffBytes = Encoding.ASCII.GetBytes("6A==\0");
    private static readonly byte[] CustomPresetBytes = Encoding.ASCII.GetBytes("7Q==\0");

    private static string GetBootConfigPath(string gameRoot) =>
        Path.Combine(NormPath(gameRoot), "AzurPromiliaJP_Data", "boot.config");

    private static string? BootKey(string line)
    {
        int eq = line.IndexOf('=');
        return eq > 0 ? line[..eq].Trim() : null;
    }

    private static Dictionary<string, string> ReadBootValues(IEnumerable<string> lines)
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var ln in lines)
        {
            var k = BootKey(ln);
            if (k != null) map[k] = ln[(ln.IndexOf('=') + 1)..].Trim();
        }
        return map;
    }

    private string? LegacyBootBackupFile(string gameDir)
    {
        if (!File.Exists(BootBackupStatePath)) return null;
        try
        {
            var st = JsonSerializer.Deserialize<BootConfigBackupState>(File.ReadAllText(BootBackupStatePath), JsonOpts);
            if (st == null || !string.Equals(NormPath(st.GameRoot), gameDir, StringComparison.OrdinalIgnoreCase)) return null;
            var f = Path.Combine(BackupDir, st.BackupSha256);
            return File.Exists(f) ? f : null;
        }
        catch { return null; }
    }

    private bool LegacyBootKeysDiffer(string gameDir)
    {
        var bak = LegacyBootBackupFile(gameDir);
        var path = GetBootConfigPath(gameDir);
        if (bak == null || !File.Exists(path)) return false;
        var before = ReadBootValues(File.ReadAllLines(bak));
        var now = ReadBootValues(File.ReadAllLines(path));
        foreach (var k in LegacyBootKeys)
        {
            before.TryGetValue(k, out var b);
            now.TryGetValue(k, out var n);
            if (!string.Equals(b, n, StringComparison.OrdinalIgnoreCase)) return true;
        }
        return false;
    }

    private static List<string> TaaValuesWeWrote(RegistryKey rk, TaaBackupState bak)
    {
        var keys = new List<string>();
        foreach (var k in bak.ValuesB64.Keys)
        {
            if (rk.GetValue(k) is not byte[] cur) continue;
            bool isTaa = Regex.IsMatch(k, @"^setting_\d+_42_h\d+$");
            var ours = isTaa ? TaaOffBytes : CustomPresetBytes;
            if (cur.AsSpan().SequenceEqual(ours)) keys.Add(k);
        }
        return keys;
    }

    private TaaBackupState? LoadTaaBackup()
    {
        if (!File.Exists(TaaBackupStatePath)) return null;
        try { return JsonSerializer.Deserialize<TaaBackupState>(File.ReadAllText(TaaBackupStatePath), JsonOpts); }
        catch { return null; }
    }

    /// <summary>True when CPDD's own mod record (mods-applied.json, read-only) has this option on. The same
    /// registry values / boot.config keys then belong to CPDD's mod, not to a leftover of our removed mods.</summary>
    /// <summary>A value from CPDD's mods-applied.json options (read-only), or null.</summary>
    private JsonElement? CpddModOption(string option)
    {
        try
        {
            if (!Directory.Exists(CpddAppData)) return null;
            foreach (var file in Directory.GetFiles(CpddAppData, "mods-applied.json", SearchOption.AllDirectories))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(file));
                if (doc.RootElement.TryGetProperty("options", out var o) && o.ValueKind == JsonValueKind.Object &&
                    o.TryGetProperty(option, out var v))
                    return v.Clone();
            }
        }
        catch { }
        return null;
    }

    private bool CpddModOn(string option)
    {
        try
        {
            if (!Directory.Exists(CpddAppData)) return false;
            foreach (var file in Directory.GetFiles(CpddAppData, "mods-applied.json", SearchOption.AllDirectories))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(file));
                if (doc.RootElement.TryGetProperty("options", out var o) && o.ValueKind == JsonValueKind.Object &&
                    o.TryGetProperty(option, out var v) && v.ValueKind == JsonValueKind.True)
                    return true;
            }
        }
        catch { }
        return false;
    }

    public List<string> GetLegacyLeftovers(string gameDir)
    {
        var list = new List<string>();
        try { if (!CpddModOn("async_shaders") && LegacyBootKeysDiffer(gameDir)) list.Add("boot.config"); } catch { }
        try
        {
            var bak = LoadTaaBackup();
            if (bak != null && !CpddModOn("disable_taa"))
            {
                using var rk = Registry.CurrentUser.OpenSubKey(YostarRegSubKey, writable: false);
                if (rk != null && TaaValuesWeWrote(rk, bak).Count > 0) list.Add("ปิด TAA");
            }
        }
        catch { }
        var fs = LoadFontOnlyState();
        if (fs is { Applied: true } && string.Equals(NormPath(fs.GameRoot), gameDir, StringComparison.OrdinalIgnoreCase))
            list.Add("ฟอนต์ไทยแบบ Font-only");
        return list;
    }

    /// <summary>Puts back what the removed optional mods changed. Touches only values those mods wrote.</summary>
    public void CleanupLegacyMods(AppConfig cfg, Action<int, string> onProgress, Action<string> onLog)
    {
        if (IsGameRunning())
            throw new InvalidOperationException("เกม AzurPromiliaJP.exe กำลังทำงานอยู่ กรุณาปิดเกมก่อน");
        var gameDir = NormPath(cfg.GameRoot);

        onProgress(20, "กำลังคืนค่า boot.config...");
        var bootBak = LegacyBootBackupFile(gameDir);
        var bootPath = GetBootConfigPath(gameDir);
        bool cpddAsync = CpddModOn("async_shaders");
        if (cpddAsync) onLog("ข้าม boot.config: ม็อด Async shaders ของ CPDD เปิดอยู่ ค่านี้เป็นของ CPDD");
        if (!cpddAsync && bootBak != null && File.Exists(bootPath))
        {
            var before = ReadBootValues(File.ReadAllLines(bootBak));
            var text = File.ReadAllText(bootPath);
            var nl = text.Contains("\r\n") ? "\r\n" : "\n";
            bool trailing = text.EndsWith('\n');
            var lines = text.Split('\n').Select(l => l.TrimEnd('\r')).ToList();
            if (trailing && lines.Count > 0 && lines[^1].Length == 0) lines.RemoveAt(lines.Count - 1);

            var outLines = new List<string>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var ln in lines)
            {
                var k = BootKey(ln);
                if (k != null && LegacyBootKeys.Contains(k, StringComparer.OrdinalIgnoreCase))
                {
                    seen.Add(k);
                    if (before.TryGetValue(k, out var v)) outLines.Add($"{k}={v}");
                    continue; // not in the game's own boot.config: the old mod added it
                }
                outLines.Add(ln);
            }
            foreach (var k in LegacyBootKeys)
                if (!seen.Contains(k) && before.TryGetValue(k, out var v)) outLines.Add($"{k}={v}");

            var newText = string.Join(nl, outLines) + (trailing ? nl : "");
            if (newText != text)
            {
                File.WriteAllText(bootPath, newText, new UTF8Encoding(false));
                onLog("คืนค่า boot.config เฉพาะค่าที่ม็อดเสริมรุ่นก่อนแก้ (Async Shaders / GC / HDR)");
            }
        }
        if (!cpddAsync && (bootBak != null || File.Exists(BootBackupStatePath)))
            try { File.Delete(BootBackupStatePath); } catch { }

        onProgress(50, "กำลังคืนค่า TAA...");
        var taa = LoadTaaBackup();
        if (taa != null && CpddModOn("disable_taa"))
            onLog("ข้าม TAA: ม็อด Disable TAA ของ CPDD เปิดอยู่ ค่านี้เป็นของ CPDD");
        else if (taa != null)
        {
            using var rk = Registry.CurrentUser.OpenSubKey(YostarRegSubKey, writable: true);
            if (rk != null)
            {
                var keys = TaaValuesWeWrote(rk, taa);
                foreach (var k in keys)
                    rk.SetValue(k, Convert.FromBase64String(taa.ValuesB64[k]), RegistryValueKind.Binary);
                if (keys.Count > 0) onLog($"คืนค่า Anti-Aliasing และ preset กราฟิกตามที่บันทึกไว้ ({keys.Count} ค่า)");
            }
            try { File.Delete(TaaBackupStatePath); } catch { }
        }

        onProgress(75, "กำลังถอนฟอนต์ไทยแบบ Font-only...");
        var fs = LoadFontOnlyState();
        if (fs is { Applied: true })
            RemoveLegacyFontOnly(onProgress, onLog);

        onProgress(100, "ล้างค่าที่ค้างจากม็อดเสริมรุ่นก่อนเรียบร้อย");
        onLog("ล้างค่าที่ค้างจากม็อดเสริมรุ่นก่อนเรียบร้อยแล้ว");
    }

    private static int? _newsArticleCount;

    /// <summary>The Thai news catalog: the text pack's copy (news updates ship with it), else the one built into the app.</summary>
    private static Stream? OpenNewsCatalog()
    {
        try
        {
            using var split = ThaiPacks.OpenSplit();
            if (split?.Header.News is { } n)
            {
                var b = DecompressBrotliSlice(split, n.PayloadOffset, n.PayloadLen);
                if (string.Equals(Convert.ToHexString(SHA256.HashData(b)), n.Sha256, StringComparison.OrdinalIgnoreCase))
                    return new MemoryStream(b);
            }
        }
        catch (Exception e) when (e is IOException or InvalidDataException or UnauthorizedAccessException) { }
        return Assembly.GetExecutingAssembly().GetManifestResourceStream(NewsCatalogResourceName);
    }

    /// <summary>Number of announcements the embedded Thai news catalog covers.</summary>
    public static int NewsArticleCount
    {
        get
        {
            if (_newsArticleCount is int n) return n;
            try
            {
                using var s = OpenNewsCatalog();
                var cat = s == null ? null : JsonSerializer.Deserialize<NewsThaiCatalog>(s, JsonOpts);
                _newsArticleCount = cat?.Articles.Count ?? 0;
            }
            catch { _newsArticleCount = 0; }
            return _newsArticleCount.Value;
        }
    }

    private static string GetNewsCacheDir() =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "AppData", "LocalLow", "YostarJP", "AzurPromiliaJP", "HTTPCache");

    private NewsPatchState? LoadNewsState()
    {
        if (!File.Exists(NewsStatePath)) return null;
        try { return JsonSerializer.Deserialize<NewsPatchState>(File.ReadAllText(NewsStatePath), JsonOpts); }
        catch { return null; }
    }

    /// <summary>Applied flag and how many cache files still hold the Thai text this app wrote.</summary>
    public (bool Applied, int Count) GetThaiNewsState()
    {
        var st = LoadNewsState();
        if (st is not { Applied: true }) return (false, 0);
        if (st.PatchedShaByPath.Count == 0) return (st.PatchedCount > 0, st.PatchedCount); // state from an older build
        int live = 0;
        foreach (var (file, sha) in st.PatchedShaByPath)
        {
            try
            {
                if (File.Exists(file) && string.Equals(CachedSha256(file), sha, StringComparison.OrdinalIgnoreCase)) live++;
            }
            catch { }
        }
        return (live > 0, live);
    }

    private static int FindHeaderEnd(byte[] data)
    {
        for (int i = 0; i <= data.Length - 4; i++)
        {
            if (data[i] == '\r' && data[i + 1] == '\n' && data[i + 2] == '\r' && data[i + 3] == '\n')
                return i + 4;
        }
        return -1;
    }

    public void SetThaiNewsEnabled(bool enable, Action<string> onLog)
    {
        if (IsGameRunning())
            throw new InvalidOperationException("เกม AzurPromiliaJP.exe กำลังทำงานอยู่ กรุณาปิดเกมก่อนจัดการประกาศข่าว");

        if (!enable)
        {
            var st = LoadNewsState();
            if (st == null) return;
            int restored = 0, skipped = 0;
            foreach (var (filePath, bakSha) in st.BackupShaByPath)
            {
                var bakFile = Path.Combine(BackupDir, bakSha);
                if (!File.Exists(bakFile) || !File.Exists(filePath)) continue;
                // The game re-downloads announcements; never put an old copy over a newer one it fetched.
                if (st.PatchedShaByPath.TryGetValue(filePath, out var ourSha) &&
                    !string.Equals(ComputeSha256(filePath), ourSha, StringComparison.OrdinalIgnoreCase))
                {
                    skipped++;
                    continue;
                }
                File.Copy(bakFile, filePath, true);
                restored++;
            }
            st.Applied = false;
            st.PatchedCount = 0;
            st.BackupShaByPath.Clear();
            st.PatchedShaByPath.Clear();
            File.WriteAllText(NewsStatePath, JsonSerializer.Serialize(st, JsonOpts));
            onLog(skipped > 0
                ? $"คืนค่าแคชประกาศข่าวต้นฉบับ {restored} ไฟล์ (ข้าม {skipped} ไฟล์ที่เกมโหลดใหม่ไปแล้ว)"
                : $"คืนค่าแคชประกาศข่าวต้นฉบับเรียบร้อย ({restored} ไฟล์)");
            return;
        }

        var cacheDir = GetNewsCacheDir();
        if (!Directory.Exists(cacheDir))
            throw new InvalidOperationException("ยังไม่พบแคชประกาศข่าวในเครื่อง กรุณาเข้าเกมและเปิดหน้าประกาศข่าวอย่างน้อย 1 ครั้ง แล้วปิดเกมมากดเปิดใช้งานอีกครั้ง");

        using var resStream = OpenNewsCatalog()
                              ?? throw new InvalidOperationException("ไม่พบฐานข้อมูลประกาศข่าวภาษาไทยในตัวแอป");
        var catalog = JsonSerializer.Deserialize<NewsThaiCatalog>(resStream, JsonOpts)
                      ?? throw new InvalidDataException("ข้อมูลประกาศข่าวภาษาไทยไม่ถูกต้อง");

        var bySha = new Dictionary<string, NewsArticleSpec>(StringComparer.OrdinalIgnoreCase);
        foreach (var a in catalog.Articles)
            if (!string.IsNullOrEmpty(a.SourceSha256))
                bySha.TryAdd(a.SourceSha256, a);
        var state = LoadNewsState() ?? new NewsPatchState();
        if (!state.Applied)
        {
            // Restored earlier: the cache files are the game's own again, old backups are stale.
            state.BackupShaByPath.Clear();
            state.PatchedShaByPath.Clear();
        }

        int patched = 0;
        foreach (var file in Directory.GetFiles(cacheDir, "*", SearchOption.AllDirectories))
        {
            if (string.Equals(Path.GetFileName(file), "Library", StringComparison.OrdinalIgnoreCase))
                continue;
            try
            {
                var raw = File.ReadAllBytes(file);
                // Already Thai from an earlier run: start again from the saved original.
                // If the game has fetched a new copy since, that copy is the original now.
                if (state.BackupShaByPath.TryGetValue(file, out var prevBakSha))
                {
                    var curSha = Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant();
                    bool stillOurs = !state.PatchedShaByPath.TryGetValue(file, out var ourSha) ||
                                     string.Equals(curSha, ourSha, StringComparison.OrdinalIgnoreCase);
                    var prevBak = Path.Combine(BackupDir, prevBakSha);
                    if (stillOurs && File.Exists(prevBak)) raw = File.ReadAllBytes(prevBak);
                    else
                    {
                        state.BackupShaByPath.Remove(file);
                        state.PatchedShaByPath.Remove(file);
                    }
                }
                int hdrEnd = FindHeaderEnd(raw);
                byte[] headerBytes = hdrEnd > 0 ? raw[..hdrEnd] : Array.Empty<byte>();
                byte[] bodyBytes = hdrEnd > 0 ? raw[hdrEnd..] : raw;

                var bodySha = Convert.ToHexString(SHA256.HashData(bodyBytes)).ToLowerInvariant();
                if (!bySha.TryGetValue(bodySha, out var art)) continue;

                // Backup original cache file
                var origFileSha = Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant();
                var bakFile = Path.Combine(BackupDir, origFileSha);
                if (!File.Exists(bakFile)) File.WriteAllBytes(bakFile, raw);
                state.BackupShaByPath[file] = origFileSha;

                // Apply byte-range replacements from right to left
                var ms = new List<byte>(bodyBytes);
                foreach (var rep in art.Replacements.OrderByDescending(r => r.Start))
                {
                    if (rep.Start < 0 || rep.End > ms.Count || rep.Start > rep.End) continue;
                    var thBytes = Encoding.UTF8.GetBytes(rep.Th);
                    ms.RemoveRange(rep.Start, rep.End - rep.Start);
                    ms.InsertRange(rep.Start, thBytes);
                }
                var newBody = ms.ToArray();

                byte[] finalBytes;
                if (headerBytes.Length > 0)
                {
                    var hdrText = Encoding.ASCII.GetString(headerBytes);
                    hdrText = Regex.Replace(hdrText, @"(?im)^Content-Length:\s*\d+", $"Content-Length: {newBody.Length}");
                    var newHdr = Encoding.ASCII.GetBytes(hdrText);
                    finalBytes = new byte[newHdr.Length + newBody.Length];
                    Buffer.BlockCopy(newHdr, 0, finalBytes, 0, newHdr.Length);
                    Buffer.BlockCopy(newBody, 0, finalBytes, newHdr.Length, newBody.Length);
                }
                else
                {
                    finalBytes = newBody;
                }

                File.WriteAllBytes(file, finalBytes);
                state.PatchedShaByPath[file] = Convert.ToHexString(SHA256.HashData(finalBytes)).ToLowerInvariant();
                patched++;
            }
            catch { }
        }

        if (patched == 0)
            throw new InvalidOperationException("ยังไม่พบแคชประกาศข่าวภาษาญี่ปุ่นในเครื่อง กรุณาเข้าเกมและเปิดหน้าประกาศข่าวอย่างน้อย 1 ครั้ง แล้วปิดเกมมากดเปิดใช้งานอีกครั้ง");

        state.Applied = true;
        state.PatchedCount = state.PatchedShaByPath.Count;
        File.WriteAllText(NewsStatePath, JsonSerializer.Serialize(state, JsonOpts));
        onLog($"แปลประกาศข่าวในเกมเป็นภาษาไทยเรียบร้อยแล้ว ({patched} บทความในแคช)");
    }
}
