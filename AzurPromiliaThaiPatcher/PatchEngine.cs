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
}

public sealed class EmbeddedPayloadHeader
{
    [JsonPropertyName("build_label")] public string BuildLabel { get; set; } = "";
    [JsonPropertyName("entries")] public List<EmbeddedPayloadEntry> Entries { get; set; } = new();
}

public sealed class AppConfig
{
    [JsonPropertyName("config_version")] public int ConfigVersion { get; set; } = 0;
    [JsonPropertyName("game_root")] public string GameRoot { get; set; } = "";
    [JsonPropertyName("thai_mod_root")] public string ThaiModRoot { get; set; } = "";
    [JsonPropertyName("cpdd_exe")] public string CpddExe { get; set; } = "";
    [JsonPropertyName("launcher_exe")] public string LauncherExe { get; set; } = "";
    [JsonPropertyName("force_dx11")] public bool ForceDx11 { get; set; } = false;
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

public sealed class OptionalModSliceEntry
{
    [JsonPropertyName("mod_id")] public string ModId { get; set; } = "";
    [JsonPropertyName("with_mods")] public List<string>? WithMods { get; set; }
    [JsonPropertyName("rel_r")] public string RelR { get; set; } = "";
    [JsonPropertyName("offset")] public long Offset { get; set; }
    [JsonPropertyName("orig_size")] public int OrigSize { get; set; }
    [JsonPropertyName("mod_size")] public int ModSize { get; set; }
    [JsonPropertyName("mf_size_off")] public long MfSizeOff { get; set; }
    [JsonPropertyName("mf_crc_off")] public long MfCrcOff { get; set; }
    [JsonPropertyName("orig_crc")] public uint OrigCrc { get; set; }
    [JsonPropertyName("mod_crc")] public uint ModCrc { get; set; }
    [JsonPropertyName("orig_sha256")] public string OrigSha256 { get; set; } = "";
    [JsonPropertyName("mod_sha256")] public string ModSha256 { get; set; } = "";
    [JsonPropertyName("orig_poff")] public long OrigPoff { get; set; }
    [JsonPropertyName("orig_plen")] public int OrigPlen { get; set; }
    [JsonPropertyName("mod_poff")] public long ModPoff { get; set; }
    [JsonPropertyName("mod_plen")] public int ModPlen { get; set; }
}

public sealed class OptionalModPayloadHeader
{
    [JsonPropertyName("schema")] public int Schema { get; set; } = 1;
    [JsonPropertyName("entries")] public List<OptionalModSliceEntry> Entries { get; set; } = new();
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
}

public sealed class CpddStatus
{
    public bool Found { get; set; }
    public string Status { get; set; } = "unknown";
    public bool Active { get; set; }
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
    public bool FontsOnlyActive { get; set; }
    public bool HasInterruptedPatch { get; set; }
    public HashSet<string> ActiveBootMods { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public HashSet<string> ActiveAssetMods { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public bool TaaDisabled { get; set; }
    public bool ThaiNewsApplied { get; set; }
}

public sealed class PatchEngine
{
    public const string EmbeddedSourceToken = "@embedded";
    private const string EmbeddedResourceName = "ThaiPatchPayload.bin";
    private const string OptionalModsResourceName = "OptionalModsPayload.bin";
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
        var ext = FindExternalPayloadPath();
        if (ext != null) return File.OpenRead(ext);
        return Assembly.GetExecutingAssembly().GetManifestResourceStream(EmbeddedResourceName);
    }

    public static bool IsPayloadAvailableLocally =>
        FindExternalPayloadPath() != null ||
        Assembly.GetExecutingAssembly().GetManifestResourceInfo(EmbeddedResourceName) != null;

    public static bool HasEmbeddedPayload => true;

    public static bool IsEmbeddedSource(string? modRoot) =>
        HasEmbeddedPayload &&
        (string.IsNullOrWhiteSpace(modRoot) ||
         string.Equals(modRoot.Trim(), EmbeddedSourceToken, StringComparison.OrdinalIgnoreCase));

    private static (EmbeddedPayloadHeader Header, long DataStartOffset) ReadEmbeddedHeader(Stream s)
    {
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

    public PatchEngine()
    {
        var localApp = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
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

    public CpddStatus GetCpddStatus(string gameRoot)
    {
        var result = new CpddStatus();
        if (string.IsNullOrWhiteSpace(gameRoot) || !Directory.Exists(CpddAppData)) return result;

        var normGame = NormPath(gameRoot);
        foreach (var file in Directory.GetFiles(CpddAppData, "gameplay-installed.json", SearchOption.AllDirectories))
        {
            try
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(file));
                var g = doc.RootElement.TryGetProperty("game", out var gp) ? NormPath(gp.GetString()) : "";
                if (string.Equals(g, normGame, StringComparison.OrdinalIgnoreCase))
                {
                    var st = doc.RootElement.TryGetProperty("status", out var sp) ? (sp.GetString() ?? "unknown") : "unknown";
                    bool engInstalled = doc.RootElement.TryGetProperty("english_installed", out var ep)
                        ? ep.GetBoolean()
                        : (st is "installed" or "applied" or "patched");
                    result.Found = true;
                    result.Status = engInstalled ? st : "graphics_or_mods_only";
                    result.Active = engInstalled;
                    return result;
                }
            }
            catch { }
        }
        return result;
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

        var fontState = LoadFontOnlyState();
        bool fontsOnlyActive = fontState is { Applied: true } &&
                               string.Equals(NormPath(fontState.GameRoot), gameDir, StringComparison.OrdinalIgnoreCase) &&
                               fontState.Files.Count > 0 &&
                               fontState.Files.All(f =>
                               {
                                   var p = Path.Combine(gameDir, f.RelPath);
                                   return File.Exists(p) && new FileInfo(p).Length == f.ModSize;
                               });
        res.FontsOnlyActive = fontsOnlyActive;
        res.ActiveBootMods = GetActiveBootMods(gameDir);
        res.ActiveAssetMods = GetActiveAssetMods(gameDir);
        res.TaaDisabled = IsTaaDisabled();
        res.ThaiNewsApplied = IsThaiNewsApplied();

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
                res.BuildSummary = $"ติดตั้งครบ {state!.Files.Count} ไฟล์ · สำรองไฟล์ต้นฉบับปลอดภัย";
                res.Detail = "พร้อมเข้าเกมผ่าน Official Launcher โดยเลือกภาษาญี่ปุ่นได้เลย";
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
            res.Title = fontsOnlyActive
                ? "CPDD + ฟอนต์ไทย (MiSans Thai + Noto Serif Thai)"
                : "ใช้งานผ่าน CPDD (ภาษาอังกฤษ)";
            res.BuildSummary = fontsOnlyActive
                ? $"สถานะ CPDD: {cpdd.Status} · ติดตั้งฟอนต์ไทยคู่กันแล้ว"
                : $"สถานะ CPDD: {cpdd.Status}";
            res.Detail = fontsOnlyActive
                ? "พร้อมใช้งานคู่กับ th.language-pack.json.gz ใน CPDD"
                : "หากต้องการสลับมาใช้แพตช์ไทยเต็มรูปแบบ กรุณาคืนค่า JP ใน CPDD ก่อน";
        }
        else
        {
            res.Code = LangStatusCode.Japanese;
            res.Title = "ภาษาญี่ปุ่นต้นฉบับ";
            res.BuildSummary = fontsOnlyActive
                ? "ติดตั้งเฉพาะฟอนต์ไทย (MiSans Thai + Noto Serif Thai) สำหรับ CPDD แล้ว"
                : (warns.Count == 0 && fileCount > 0
                    ? $"ตัวเกมตรงกับม็อดภาษาไทย ({buildLabel})"
                    : (warns.Count > 0 ? "คำเตือน: เวอร์ชันเกมไม่ตรงกับม็อดไทย" : "ยังไม่ได้เลือกแหล่งม็อดภาษาไทย"));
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

        var cpdd = GetCpddStatus(gameDir);
        if (cpdd.Active)
            throw new InvalidOperationException("CPDD English Patch กำลังติดตั้งอยู่ กรุณาเปิด CPDD แล้วกด 'Restore Japanese' ก่อนติดตั้งภาษาไทย");

        var existingState = LoadState();
        if (existingState is { Applied: true })
        {
            onLog("พบภาษาไทยติดตั้งอยู่แล้ว — คืนค่าไฟล์ต้นฉบับ JP ก่อนติดตั้งใหม่...");
            RestoreJapanese(cfg, onProgress, onLog);
        }

        var existingFontState = LoadFontOnlyState();
        if (existingFontState is { Applied: true })
        {
            onLog("พบฟอนต์ไทยแบบ Font-only ติดตั้งอยู่ — ล้างสถานะเดิมก่อนติดตั้งแพตช์เต็ม...");
            RemoveThaiFontsForCpdd(cfg, onProgress, onLog);
        }

        if (IsEmbeddedSource(cfg.ThaiModRoot))
        {
            var savedMods = GetActiveAssetMods(gameDir).ToList();
            if (savedMods.Count > 0)
            {
                onLog($"พบม็อดเสริมที่เปิดอยู่ {savedMods.Count} รายการ — พักชั่วคราวระหว่างติดตั้งแพตช์ไทย...");
                foreach (var m in savedMods) SetAssetModEnabled(cfg, m, false, _ => { });
            }
            ApplyThaiEmbedded(gameDir, onProgress, onLog);
            if (savedMods.Count > 0)
            {
                foreach (var m in savedMods) SetAssetModEnabled(cfg, m, true, onLog);
                onLog($"ติดตั้งม็อดเสริมเดิมกลับคืนครบ {savedMods.Count} รายการเรียบร้อย");
            }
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
                              ?? throw new InvalidOperationException("ไม่พบไฟล์แพตช์ (ThaiPatchPayload.bin) กรุณาวางไฟล์ไว้โฟลเดอร์เดียวกับตัวแอป");

        var (header, dataStart) = ReadEmbeddedHeader(resStream);
        int total = header.Entries.Count;
        onLog($"เริ่มติดตั้งม็อดภาษาไทยแบบฝังในตัวแอป ({total} ไฟล์ · {header.BuildLabel})...");

        var defaultManifestEntry = header.Entries.FirstOrDefault(e =>
            Path.GetFileName(e.RelPath).StartsWith("0release_default_package_", StringComparison.OrdinalIgnoreCase) &&
            e.RelPath.EndsWith(".bytes", StringComparison.OrdinalIgnoreCase));
        if (defaultManifestEntry != null)
        {
            var expectedDefaultManifest = Path.Combine(gameDir, defaultManifestEntry.RelPath);
            if (!File.Exists(expectedDefaultManifest))
            {
                var expectedBuild = Path.GetFileNameWithoutExtension(defaultManifestEntry.RelPath).Replace("0release_default_package_", "");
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

        for (int i = 0; i < total; i++)
        {
            var entry = header.Entries[i];
            var rel = entry.RelPath;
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

                onLog($"กำลังอัปเดตตาราง manifest แบบร่วมกับ CPDD: {Path.GetFileName(rel)}...");
                var mfBytes = File.ReadAllBytes(backupFile);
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
                File.WriteAllBytes(dst, mfBytes);
                allowDynamicSha = true;
            }
            else if (entry.Mode == "md5_of_prev")
            {
                var prevPath = Path.Combine(gameDir, header.Entries[i - 1].RelPath);
                var prevBytes = File.ReadAllBytes(prevPath);
                var md5Hex = Convert.ToHexString(MD5.HashData(prevBytes)).ToLowerInvariant();
                File.WriteAllBytes(dst, Encoding.ASCII.GetBytes(md5Hex));
                allowDynamicSha = true;
            }
            else if (entry.Mode == "delta")
            {
                if (!existedBefore || string.IsNullOrEmpty(backupFile))
                    throw new FileNotFoundException($"ไม่พบไฟล์ต้นฉบับ JP สำหรับแพตช์ส่วนต่าง: {rel}");

                if (!string.IsNullOrEmpty(entry.JpSha256) &&
                    !string.Equals(backupSha, entry.JpSha256, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        $"ไฟล์ต้นฉบับ JP ไม่ตรงกับเวอร์ชันที่รองรับ ({Path.GetFileName(rel)})\n" +
                        $"หากเกมมีการอัปเดตหรือลงม็อดอื่นอยู่ กรุณาคืนค่าภาษาญี่ปุ่นหรือซ่อมแซมไฟล์เกมก่อน");
                }

                onLog($"กำลังประกอบแพตช์ Delta: {Path.GetFileName(rel)}...");
                var jpBytes = File.ReadAllBytes(backupFile);
                if (!string.IsNullOrEmpty(entry.JpPadB64))
                    XorRPayloadInPlace(jpBytes, Convert.FromBase64String(entry.JpPadB64));

                var ops = DecompressBrotliSlice(resStream, dataStart + entry.PayloadOffset, entry.PayloadLen);
                var rebuilt = ApplyDeltaOps(jpBytes, ops, entry.ModSize);
                if (!string.IsNullOrEmpty(entry.ThPadB64))
                    XorRPayloadInPlace(rebuilt, Convert.FromBase64String(entry.ThPadB64));

                File.WriteAllBytes(dst, rebuilt);
            }
            else
            {
                var fullBytes = DecompressBrotliSlice(resStream, dataStart + entry.PayloadOffset, entry.PayloadLen);
                File.WriteAllBytes(dst, fullBytes);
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
            Files = records,
            CreatedDirs = createdDirs
        });
        ClearJournal();
        InstallFullTextHotfix(gameDir, onLog);

        onProgress(100, "ติดตั้งภาษาไทยเสร็จสมบูรณ์!");
        onLog($"ติดตั้งภาษาไทยสำเร็จครบ {records.Count} ไฟล์จากแพตช์ในตัวแอป (SHA-256 Verified)");
    }

    private static string GetHotfixDir() =>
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
            onLog("ข้ามการแสดงชื่อเควสต์เต็ม: เกมเวอร์ชันนี้ยังไม่ได้ตรวจสอบ (ชื่อเควสต์ยาวอาจถูกตัดเป็น …)");
            return;
        }

        var dir = GetHotfixDir();
        Directory.CreateDirectory(dir);
        var dllPath = Path.Combine(dir, "Assembly-CSharp.dll");
        var xmlPath = Path.Combine(dir, "hotfix_manifest.xml");
        var ownDllSha = Convert.ToHexString(SHA256.HashData(dllBytes)).ToLowerInvariant();
        if (File.Exists(dllPath) && !string.Equals(ComputeSha256(dllPath), ownDllSha, StringComparison.OrdinalIgnoreCase))
        {
            onLog("ข้ามการติดตั้ง hotfix แสดงชื่อเควสต์เต็ม: มี hotfix ของเครื่องมืออื่นอยู่แล้ว (เช่น CPDD) — ไม่ทับไฟล์เดิม");
            return;
        }

        File.WriteAllBytes(dllPath, dllBytes);
        File.WriteAllBytes(xmlPath, xmlBytes);
        onLog("ติดตั้ง hotfix แสดงชื่อเควสต์และชื่อจุดโต้ตอบแบบเต็ม (ไม่ตัดเป็น …)");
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
                if (!string.IsNullOrEmpty(entry.JpPadB64))
                    XorRPayloadInPlace(jpBytes, Convert.FromBase64String(entry.JpPadB64));
                var ops = DecompressBrotliSlice(resStream, dataStart + entry.PayloadOffset, entry.PayloadLen);
                outBytes = ApplyDeltaOps(jpBytes, ops, entry.ModSize);
                if (!string.IsNullOrEmpty(entry.ThPadB64))
                    XorRPayloadInPlace(outBytes, Convert.FromBase64String(entry.ThPadB64));
            }
            else
            {
                outBytes = DecompressBrotliSlice(resStream, dataStart + entry.PayloadOffset, entry.PayloadLen);
            }
            prevOut = outBytes;
            var sha = Convert.ToHexString(SHA256.HashData(outBytes)).ToLowerInvariant();
            if (entry.Mode is not ("manifest_patch" or "md5_of_prev") &&
                (!string.Equals(sha, entry.ModSha256, StringComparison.OrdinalIgnoreCase) || outBytes.LongLength != entry.ModSize))
                throw new InvalidDataException($"VERIFY FAILED on {entry.RelPath}: sha={sha} expected={entry.ModSha256} len={outBytes.LongLength} expectedLen={entry.ModSize}");
            passed++;
            sb.AppendLine($"  [PASS] {entry.Mode,-14} {Path.GetFileName(entry.RelPath),-44} {outBytes.LongLength,12:N0} bytes sha256={sha[..16]}...");
        }
        sb.AppendLine($"ALL {passed}/{header.Entries.Count} EMBEDDED ENTRIES VERIFIED BIT-EXACT!");
        return sb.ToString();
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
                if (File.Exists(dst) && string.Equals(ComputeSha256(dst), entry.BackupSha256, StringComparison.OrdinalIgnoreCase))
                {
                    onLog($"ไฟล์ตรงต้นฉบับ JP อยู่แล้ว: {Path.GetFileName(entry.RelPath)}");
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

        // Disable active optional asset mods & restore stock boot.config so Yostar Official Launcher verifies 100% clean
        var activeMods = GetActiveAssetMods(gameDir).ToList();
        if (activeMods.Count > 0)
        {
            foreach (var m in activeMods)
            {
                try { SetAssetModEnabled(cfg, m, false, onLog); } catch { }
            }
            onLog($"ปิดม็อดเสริมที่เปิดค้างไว้ ({activeMods.Count} รายการ) เพื่อคืนไฟล์ต้นฉบับสมบูรณ์");
        }

        if (File.Exists(BootBackupStatePath))
        {
            try
            {
                var bst = JsonSerializer.Deserialize<BootConfigBackupState>(File.ReadAllText(BootBackupStatePath), JsonOpts);
                if (bst != null && string.Equals(NormPath(bst.GameRoot), gameDir, StringComparison.OrdinalIgnoreCase))
                {
                    var bFile = Path.Combine(BackupDir, bst.BackupSha256);
                    var bDst = GetBootConfigPath(gameDir);
                    if (File.Exists(bFile) && Directory.Exists(Path.GetDirectoryName(bDst)!))
                    {
                        File.Copy(bFile, bDst, true);
                        onLog("คืนค่า boot.config ต้นฉบับ (ป้องกัน Launcher แจ้ง file corrupted)");
                    }
                }
            }
            catch { }
        }

        onProgress(100, "คืนค่าภาษาญี่ปุ่นต้นฉบับเรียบร้อย!");
        onLog("Japanese is restored — พร้อมอัปเดตเกมผ่าน Official Launcher โดยไม่ฟ้อง file corrupted แล้ว");
    }

    public void ApplyThaiFontsForCpdd(AppConfig cfg, Action<int, string> onProgress, Action<string> onLog)
    {
        if (IsGameRunning())
            throw new InvalidOperationException("เกม AzurPromiliaJP.exe กำลังทำงานอยู่ กรุณาปิดเกมก่อนติดตั้งฟอนต์ไทย");

        var gameDir = NormPath(cfg.GameRoot);
        if (!File.Exists(Path.Combine(gameDir, "AzurPromiliaJP.exe")))
            throw new InvalidOperationException($"ไม่พบ AzurPromiliaJP.exe ใน: {gameDir}");

        var fullState = LoadState();
        if (fullState is { Applied: true } &&
            string.Equals(NormPath(fullState.GameRoot), gameDir, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("ติดตั้งแพตช์ภาษาไทยแบบเต็มอยู่แล้ว (มีฟอนต์ไทย MiSans Thai + Noto Serif Thai ครบอยู่ในตัวแล้ว)");
        }

        using var resStream = OpenPayloadStream()
                              ?? throw new InvalidOperationException("ไม่พบไฟล์แพตช์ (ThaiPatchPayload.bin) กรุณาวางไฟล์ไว้โฟลเดอร์เดียวกับตัวแอป");

        var (header, dataStart) = ReadEmbeddedHeader(resStream);
        var fontEntries = header.Entries.Where(e => IsStaticPackageEntry(e.RelPath)).ToList();
        if (fontEntries.Count == 0)
            throw new InvalidOperationException("ไม่พบไฟล์ฟอนต์ไทย (static_package) ในแพตช์ที่ฝังอยู่");

        onLog($"เริ่มติดตั้งเฉพาะฟอนต์ไทย MiSans Thai + Noto Serif Thai สำหรับ CPDD ({fontEntries.Count} ไฟล์)...");
        var defaultManifestEntry = header.Entries.FirstOrDefault(e =>
            Path.GetFileName(e.RelPath).StartsWith("0release_default_package_", StringComparison.OrdinalIgnoreCase) &&
            e.RelPath.EndsWith(".bytes", StringComparison.OrdinalIgnoreCase));
        if (defaultManifestEntry != null)
        {
            var expectedDefaultManifest = Path.Combine(gameDir, defaultManifestEntry.RelPath);
            if (!File.Exists(expectedDefaultManifest))
            {
                var expectedBuild = Path.GetFileNameWithoutExtension(defaultManifestEntry.RelPath).Replace("0release_default_package_", "");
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

        for (int i = 0; i < fontEntries.Count; i++)
        {
            var entry = fontEntries[i];
            var rel = entry.RelPath;
            var dst = Path.Combine(gameDir, rel);
            var dstDir = Path.GetDirectoryName(dst)!;
            int pct = (int)((i + 1) * 100.0 / fontEntries.Count);

            onProgress(pct, $"ฟอนต์ไทย ({i + 1}/{fontEntries.Count}) {Path.GetFileName(rel)}");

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
                    File.Copy(dst, backupFile, true);
                }
            }

            var fullBytes = DecompressBrotliSlice(resStream, dataStart + entry.PayloadOffset, entry.PayloadLen);
            File.WriteAllBytes(dst, fullBytes);

            var verifySha = ComputeSha256(dst);
            if (!string.Equals(verifySha, entry.ModSha256, StringComparison.OrdinalIgnoreCase))
                throw new IOException($"ตรวจสอบ SHA-256 ฟอนต์ไทยไม่ผ่าน: {rel}");

            onLog($"ติดตั้งไฟล์ฟอนต์: {Path.GetFileName(rel)}");
            records.Add(new PatchedFileRecord
            {
                RelPath = rel,
                ExistedBefore = existedBefore,
                BackupSha256 = backupSha,
                BackupSize = backupSize,
                ModSha256 = entry.ModSha256,
                ModSize = entry.ModSize
            });
        }

        SaveFontOnlyState(new PatchState
        {
            Schema = 1,
            Applied = true,
            AppliedAt = DateTimeOffset.Now.ToString("o"),
            GameRoot = gameDir,
            ModSource = EmbeddedSourceToken + ":fonts-only",
            Files = records,
            CreatedDirs = createdDirs
        });

        onProgress(100, "ติดตั้งฟอนต์ไทยสำหรับ CPDD เรียบร้อย!");
        onLog($"ติดตั้งฟอนต์ไทย MiSans Thai + Noto Serif Thai ครบ {records.Count} ไฟล์ (SHA-256 Verified · ไม่ชนกับ CPDD)");
    }

    public void RemoveThaiFontsForCpdd(AppConfig cfg, Action<int, string> onProgress, Action<string> onLog)
    {
        if (IsGameRunning())
            throw new InvalidOperationException("เกม AzurPromiliaJP.exe กำลังทำงานอยู่ กรุณาปิดเกมก่อนถอนฟอนต์ไทย");

        var state = LoadFontOnlyState();
        if (state == null || !state.Applied)
        {
            onProgress(100, "ยังไม่ได้ติดตั้งฟอนต์ไทยแบบ Font-only");
            onLog("ไม่พบฟอนต์ไทยแบบ Font-only ที่ติดตั้งอยู่");
            return;
        }

        var gameDir = NormPath(state.GameRoot);
        int total = Math.Max(1, state.Files.Count);
        onLog($"เริ่มถอนฟอนต์ไทยสำหรับ CPDD ({state.Files.Count} ไฟล์)...");

        for (int i = 0; i < state.Files.Count; i++)
        {
            var entry = state.Files[i];
            var dst = Path.Combine(gameDir, entry.RelPath);
            int pct = (int)((i + 1) * 100.0 / total);
            onProgress(pct, $"กำลังถอนฟอนต์ ({i + 1}/{total}) {Path.GetFileName(entry.RelPath)}");

            if (entry.ExistedBefore)
            {
                var backupFile = Path.Combine(BackupDir, entry.BackupSha256);
                if (File.Exists(backupFile))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(dst)!);
                    File.Copy(backupFile, dst, true);
                    onLog($"คืนค่าไฟล์เดิม: {Path.GetFileName(entry.RelPath)}");
                }
            }
            else if (File.Exists(dst))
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
        onLog("ถอนฟอนต์ไทย MiSans Thai + Noto Serif Thai เรียบร้อยแล้ว (ไฟล์ของ CPDD ยังอยู่ครบ)");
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
                foreach (var e in header.Entries.Where(x => !string.IsNullOrEmpty(x.JpSha256)))
                    targets.Add((e.RelPath, e.JpSha256!, "ต้นฉบับ JP"));
            }
        }

        int ok = 0;
        int total = Math.Max(1, targets.Count);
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
                issues.Add($"SHA-256 ไม่ตรง ({label}): {Path.GetFileName(rel)}");
            }
        }

        onProgress(100, issues.Count == 0 ? "ตรวจสอบ SHA-256 ผ่านทั้งหมด" : $"พบข้อผิดพลาด {issues.Count} รายการ");
        if (issues.Count == 0)
            onLog($"ตรวจสอบ SHA-256 ผ่านครบ {ok}/{targets.Count} ไฟล์ 100%");
        else
            onLog($"ตรวจสอบ SHA-256 พบปัญหา {issues.Count} รายการ: {string.Join(", ", issues)}");

        return (targets.Count, ok, issues);
    }

    private static readonly Dictionary<string, (string Key, string OnVal, string OffVal, string Title)> BootModDefs = new(StringComparer.OrdinalIgnoreCase)
    {
        ["async_shaders"]   = ("d3d11-runtime-async-shader", "1", "0", "Async Shaders (DX11)"),
        ["low_shader_wait"] = ("d3d11-runtime-async-shader-wait-budget-ms", "2.000000", "5.000000", "ลดเวลาหน่วง Async Shader (2ms)"),
        ["low_gc_slice"]    = ("gc-max-time-slice", "1", "3", "ลดอาการเฟรมสะดุดจาก GC (1ms)"),
        ["hdr_display"]     = ("hdr-display-enabled", "1", "0", "เปิดโหมด HDR Display"),
    };

    private static string GetBootConfigPath(string gameRoot) =>
        Path.Combine(NormPath(gameRoot), "AzurPromiliaJP_Data", "boot.config");

    public HashSet<string> GetActiveBootMods(string gameRoot)
    {
        var active = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var path = GetBootConfigPath(gameRoot);
        if (string.IsNullOrWhiteSpace(gameRoot) || !File.Exists(path)) return active;
        try
        {
            var lines = File.ReadAllLines(path);
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var ln in lines)
            {
                int eq = ln.IndexOf('=');
                if (eq > 0) map[ln[..eq].Trim()] = ln[(eq + 1)..].Trim();
            }
            foreach (var (id, def) in BootModDefs)
            {
                if (map.TryGetValue(def.Key, out var v) && string.Equals(v, def.OnVal, StringComparison.OrdinalIgnoreCase))
                    active.Add(id);
            }
        }
        catch { }
        return active;
    }

    private void EnsureBootConfigBackup(string gameDir)
    {
        var path = GetBootConfigPath(gameDir);
        if (!File.Exists(path)) return;
        if (File.Exists(BootBackupStatePath))
        {
            try
            {
                var existing = JsonSerializer.Deserialize<BootConfigBackupState>(File.ReadAllText(BootBackupStatePath), JsonOpts);
                if (existing != null &&
                    string.Equals(NormPath(existing.GameRoot), gameDir, StringComparison.OrdinalIgnoreCase) &&
                    File.Exists(Path.Combine(BackupDir, existing.BackupSha256)))
                    return;
            }
            catch { }
        }
        var sha = ComputeSha256(path);
        var backupFile = Path.Combine(BackupDir, sha);
        if (!File.Exists(backupFile)) File.Copy(path, backupFile, true);
        File.WriteAllText(BootBackupStatePath, JsonSerializer.Serialize(new BootConfigBackupState
        {
            GameRoot = gameDir,
            BackupSha256 = sha
        }, JsonOpts));
    }

    public void SetBootModEnabled(AppConfig cfg, string modId, bool enable, Action<string> onLog)
    {
        if (IsGameRunning())
            throw new InvalidOperationException("เกม AzurPromiliaJP.exe กำลังทำงานอยู่ กรุณาปิดเกมก่อนปรับแต่งม็อดเสริม");

        if (!BootModDefs.TryGetValue(modId, out var def))
            throw new ArgumentException($"ไม่รู้จักม็อดเสริม: {modId}");

        var gameDir = NormPath(cfg.GameRoot);
        var path = GetBootConfigPath(gameDir);
        if (!File.Exists(path))
            throw new FileNotFoundException($"ไม่พบไฟล์ boot.config ในโฟลเดอร์เกม: {path}");

        EnsureBootConfigBackup(gameDir);

        var lines = File.ReadAllLines(path).ToList();
        var targetVal = enable ? def.OnVal : def.OffVal;
        bool replaced = false;
        for (int i = 0; i < lines.Count; i++)
        {
            int eq = lines[i].IndexOf('=');
            if (eq > 0 && string.Equals(lines[i][..eq].Trim(), def.Key, StringComparison.OrdinalIgnoreCase))
            {
                lines[i] = $"{def.Key}={targetVal}";
                replaced = true;
                break;
            }
        }
        if (!replaced) lines.Add($"{def.Key}={targetVal}");
        File.WriteAllLines(path, lines, new UTF8Encoding(false));
        onLog($"{(enable ? "เปิดใช้งาน" : "ปิดใช้งาน")}ม็อดเสริม: {def.Title} ({def.Key}={targetVal})");
    }

    public void ResetAllOptionalMods(AppConfig cfg, Action<int, string> onProgress, Action<string> onLog)
    {
        if (IsGameRunning())
            throw new InvalidOperationException("เกม AzurPromiliaJP.exe กำลังทำงานอยู่ กรุณาปิดเกมก่อนล้างม็อดเสริม");

        var gameDir = NormPath(cfg.GameRoot);
        onProgress(35, "กำลังคืนค่า boot.config ต้นฉบับ...");
        if (File.Exists(BootBackupStatePath))
        {
            try
            {
                var st = JsonSerializer.Deserialize<BootConfigBackupState>(File.ReadAllText(BootBackupStatePath), JsonOpts);
                if (st != null && string.Equals(NormPath(st.GameRoot), gameDir, StringComparison.OrdinalIgnoreCase))
                {
                    var backupFile = Path.Combine(BackupDir, st.BackupSha256);
                    var dst = GetBootConfigPath(gameDir);
                    if (File.Exists(backupFile) && Directory.Exists(Path.GetDirectoryName(dst)!))
                    {
                        File.Copy(backupFile, dst, true);
                        onLog("คืนค่า boot.config ต้นฉบับเรียบร้อยแล้ว");
                    }
                }
            }
            catch { }
        }
        else
        {
            var dst = GetBootConfigPath(gameDir);
            if (File.Exists(dst))
            {
                foreach (var id in BootModDefs.Keys)
                    SetBootModEnabled(cfg, id, false, onLog);
            }
        }

        var fontState = LoadFontOnlyState();
        if (fontState is { Applied: true })
        {
            onProgress(60, "กำลังถอนฟอนต์ไทยแบบ Font-only...");
            RemoveThaiFontsForCpdd(cfg, onProgress, onLog);
        }

        var activeAssetMods = GetActiveAssetMods(gameDir).ToList();
        if (activeAssetMods.Count > 0)
        {
            onProgress(80, "กำลังคืนค่าม็อดเสริมไฟล์เกม...");
            foreach (var m in activeAssetMods)
                SetAssetModEnabled(cfg, m, false, onLog);
        }

        if (IsTaaDisabled())
        {
            onProgress(88, "กำลังคืนค่า TAA เป็นค่าเดิม...");
            SetTaaDisabled(false, onLog);
        }

        if (IsThaiNewsApplied())
        {
            onProgress(94, "กำลังคืนค่าแคชประกาศข่าวต้นฉบับ...");
            SetThaiNewsEnabled(false, onLog);
        }

        onProgress(100, "ล้างม็อดเสริมทั้งหมดเรียบร้อย!");
        onLog("คืนค่าม็อดเสริมทั้งหมดเป็นค่าเริ่มต้นเรียบร้อยแล้ว");
    }

    private static (OptionalModPayloadHeader Header, long DataStartOffset)? TryReadOptionalModsHeader(Stream s)
    {
        var magic = new byte[8];
        s.ReadExactly(magic);
        if (Encoding.ASCII.GetString(magic) != "APOM0001") return null;
        var lenBuf = new byte[4];
        s.ReadExactly(lenBuf);
        int hdrLen = BinaryPrimitives.ReadInt32LittleEndian(lenBuf);
        var hdrBytes = new byte[hdrLen];
        s.ReadExactly(hdrBytes);
        var header = JsonSerializer.Deserialize<OptionalModPayloadHeader>(hdrBytes, JsonOpts);
        if (header == null) return null;
        return (header, 12L + hdrLen);
    }

    public HashSet<string> GetActiveAssetMods(string gameRoot)
    {
        var active = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (string.IsNullOrWhiteSpace(gameRoot) || !Directory.Exists(gameRoot)) return active;
        using var resStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(OptionalModsResourceName);
        if (resStream == null) return active;
        var parsed = TryReadOptionalModsHeader(resStream);
        if (parsed == null) return active;

        foreach (var grp in parsed.Value.Header.Entries.GroupBy(e => e.ModId, StringComparer.OrdinalIgnoreCase))
        {
            var first = grp.First();
            var rPath = Path.Combine(gameRoot, first.RelR);
            if (!File.Exists(rPath)) continue;
            try
            {
                using var fs = File.OpenRead(rPath);
                if (fs.Length < first.Offset + first.ModSize) continue;
                fs.Position = first.Offset;
                var buf = new byte[first.ModSize];
                fs.ReadExactly(buf);
                var sha = Convert.ToHexString(SHA256.HashData(buf)).ToLowerInvariant();
                if (string.Equals(sha, first.ModSha256, StringComparison.OrdinalIgnoreCase))
                    active.Add(grp.Key);
            }
            catch { }
        }
        return active;
    }

    private static readonly Dictionary<string, string> AssetModTitles = new(StringComparer.OrdinalIgnoreCase)
    {
        ["disable_motion_blur"]         = "ปิด Motion Blur",
        ["disable_radial_blur"]         = "ปิด Radial Blur",
        ["disable_shared_camera_shake"] = "ปิดกล้องสั่น (Shared Camera Shake)",
        ["no_camera_fade"]              = "ไม่ซ่อนตัวละครเมื่อซูมใกล้",
        ["hide_hud_uid"]                = "ซ่อนเลข UID บนหน้าจอ",
    };

    public void SetAssetModEnabled(AppConfig cfg, string modId, bool enable, Action<string> onLog)
    {
        if (IsGameRunning())
            throw new InvalidOperationException("เกม AzurPromiliaJP.exe กำลังทำงานอยู่ กรุณาปิดเกมก่อนปรับแต่งม็อดเสริม");

        var gameDir = NormPath(cfg.GameRoot);
        if (!File.Exists(Path.Combine(gameDir, "AzurPromiliaJP.exe")))
            throw new InvalidOperationException($"ไม่พบ AzurPromiliaJP.exe ใน: {gameDir}");

        using var resStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(OptionalModsResourceName)
                              ?? throw new InvalidOperationException("ไม่พบแพ็กเกจม็อดเสริมในตัวแอป (OptionalModsPayload.bin)");
        var parsed = TryReadOptionalModsHeader(resStream)
                     ?? throw new InvalidDataException("แพ็กเกจม็อดเสริมในตัวแอปไม่ถูกต้อง");

        var activeNow = GetActiveAssetMods(gameDir);
        var slices = parsed.Header.Entries
            .Where(e => string.Equals(e.ModId, modId, StringComparison.OrdinalIgnoreCase))
            .Where(e =>
            {
                var wm = e.WithMods ?? new List<string>();
                if (!enable) return wm.Count == 0;
                return wm.Count == 0
                    ? !parsed.Header.Entries.Any(o => string.Equals(o.ModId, modId, StringComparison.OrdinalIgnoreCase)
                        && o.RelR == e.RelR && o.Offset == e.Offset
                        && o.WithMods is { Count: > 0 } && o.WithMods.All(m => activeNow.Contains(m)))
                    : wm.All(m => activeNow.Contains(m));
            })
            .ToList();
        if (slices.Count == 0)
            throw new ArgumentException($"ไม่พบข้อมูลม็อดเสริม: {modId}");

        long dataStart = parsed.DataStartOffset;
        var mfDir = Path.Combine(gameDir, "AzurPromiliaJP_Data", ".res", "default_package", "ManifestFiles");
        var mfPath = Directory.Exists(mfDir)
            ? Directory.GetFiles(mfDir, "0release_default_package_*.bytes").OrderByDescending(x => x).FirstOrDefault() ?? ""
            : "";
        var hashPath = string.IsNullOrEmpty(mfPath) ? "" : Path.ChangeExtension(mfPath, ".hash");
        bool touchedManifest = false;
        var szBuf = new byte[8];
        var crcBuf = new byte[4];

        foreach (var sl in slices)
        {
            var rPath = Path.Combine(gameDir, sl.RelR);
            if (!File.Exists(rPath)) continue;

            var payloadBytes = enable
                ? DecompressBrotliSlice(resStream, dataStart + sl.ModPoff, sl.ModPlen)
                : DecompressBrotliSlice(resStream, dataStart + sl.OrigPoff, sl.OrigPlen);

            var expectedSha = enable ? sl.ModSha256 : sl.OrigSha256;
            var actualSha = Convert.ToHexString(SHA256.HashData(payloadBytes)).ToLowerInvariant();
            if (!string.Equals(actualSha, expectedSha, StringComparison.OrdinalIgnoreCase))
                throw new IOException($"ตรวจสอบ SHA-256 ม็อดเสริมไม่ผ่าน: {modId}");

            using (var fs = new FileStream(rPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                fs.Position = sl.Offset;
                fs.Write(payloadBytes, 0, payloadBytes.Length);
            }

            if (sl.MfSizeOff >= 0 && sl.MfCrcOff >= 0 && File.Exists(mfPath))
            {
                using var mfs = new FileStream(mfPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
                if (mfs.Length >= sl.MfCrcOff + 4)
                {
                    BinaryPrimitives.WriteInt64LittleEndian(szBuf, enable ? sl.ModSize : sl.OrigSize);
                    mfs.Position = sl.MfSizeOff;
                    mfs.Write(szBuf, 0, 8);

                    BinaryPrimitives.WriteUInt32LittleEndian(crcBuf, enable ? sl.ModCrc : sl.OrigCrc);
                    mfs.Position = sl.MfCrcOff;
                    mfs.Write(crcBuf, 0, 4);
                    touchedManifest = true;
                }
            }
        }

        if (touchedManifest && File.Exists(mfPath))
        {
            using var md5 = MD5.Create();
            using var mfs = File.OpenRead(mfPath);
            var md5Hex = Convert.ToHexString(md5.ComputeHash(mfs)).ToLowerInvariant();
            File.WriteAllText(hashPath, md5Hex, new UTF8Encoding(false));
        }

        var title = AssetModTitles.TryGetValue(modId, out var t) ? t : modId;
        onLog($"{(enable ? "เปิดใช้งาน" : "ปิดใช้งาน")}ม็อดเสริม: {title} ({slices.Count} ตำแหน่ง · SHA-256 Verified)");
    }

    private const string YostarRegSubKey = @"Software\YostarJP\AzurPromiliaJP";
    private static readonly byte[] TaaOffBytes = Encoding.ASCII.GetBytes("6A==\0");      // "1" (TAA OFF)
    private static readonly byte[] TaaOnDefaultBytes = Encoding.ASCII.GetBytes("6w==\0"); // "2" (TAA ON)
    private static readonly byte[] CustomPresetBytes = Encoding.ASCII.GetBytes("7Q==\0"); // "4" (Custom preset)

    public bool IsTaaDisabled()
    {
        try
        {
            using var rk = Registry.CurrentUser.OpenSubKey(YostarRegSubKey, writable: false);
            if (rk == null) return false;
            var names = rk.GetValueNames();
            var taaKeys = names.Where(n => Regex.IsMatch(n, @"^setting_\d+_42_h\d+$")).ToList();
            if (taaKeys.Count == 0) return false;
            foreach (var k in taaKeys)
            {
                if (rk.GetValue(k) is byte[] bytes)
                {
                    var s = Encoding.ASCII.GetString(bytes).TrimEnd('\0');
                    if (s == "6A==") return true;
                }
            }
        }
        catch { }
        return false;
    }

    public void SetTaaDisabled(bool disable, Action<string> onLog)
    {
        if (IsGameRunning())
            throw new InvalidOperationException("เกม AzurPromiliaJP.exe กำลังทำงานอยู่ กรุณาปิดเกมก่อนตั้งค่า TAA");

        using var rk = Registry.CurrentUser.OpenSubKey(YostarRegSubKey, writable: true);
        if (rk == null)
            throw new InvalidOperationException("ยังไม่พบข้อมูลการตั้งค่ากราฟิกของเกม กรุณาเข้าเกมอย่างน้อย 1 ครั้งแล้วปิดเกมก่อน");

        var names = rk.GetValueNames();
        var taaKeys = names.Where(n => Regex.IsMatch(n, @"^setting_\d+_42_h\d+$")).ToList();
        var presetKeys = names.Where(n => Regex.IsMatch(n, @"^setting_\d+_36_h\d+$")).ToList();
        if (taaKeys.Count == 0)
            throw new InvalidOperationException("ยังไม่พบค่า Anti-Aliasing (setting_*_42) ใน Registry กรุณาเข้าเกมและเปิดหน้าตั้งค่ากราฟิก 1 ครั้งแล้วปิดเกมก่อน");

        if (disable)
        {
            if (!File.Exists(TaaBackupStatePath))
            {
                var bak = new TaaBackupState();
                foreach (var k in taaKeys.Concat(presetKeys))
                {
                    if (rk.GetValue(k) is byte[] orig)
                        bak.ValuesB64[k] = Convert.ToBase64String(orig);
                }
                File.WriteAllText(TaaBackupStatePath, JsonSerializer.Serialize(bak, JsonOpts));
            }

            foreach (var k in taaKeys)
                rk.SetValue(k, TaaOffBytes, RegistryValueKind.Binary);
            foreach (var k in presetKeys)
                rk.SetValue(k, CustomPresetBytes, RegistryValueKind.Binary);

            onLog($"ปิดใช้งาน TAA (Anti-Aliasing) เรียบร้อยแล้ว ({taaKeys.Count} โปรไฟล์)");
        }
        else
        {
            bool restored = false;
            if (File.Exists(TaaBackupStatePath))
            {
                try
                {
                    var bak = JsonSerializer.Deserialize<TaaBackupState>(File.ReadAllText(TaaBackupStatePath), JsonOpts);
                    if (bak != null && bak.ValuesB64.Count > 0)
                    {
                        foreach (var (k, b64) in bak.ValuesB64)
                            rk.SetValue(k, Convert.FromBase64String(b64), RegistryValueKind.Binary);
                        restored = true;
                    }
                }
                catch { }
            }
            if (!restored)
            {
                foreach (var k in taaKeys)
                    rk.SetValue(k, TaaOnDefaultBytes, RegistryValueKind.Binary);
            }
            onLog("คืนค่าการตั้งค่า TAA (Anti-Aliasing) กลับเป็นปกติเรียบร้อยแล้ว");
        }
    }

    private static string GetNewsCacheDir() =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "AppData", "LocalLow", "YostarJP", "AzurPromiliaJP", "HTTPCache");

    public bool IsThaiNewsApplied()
    {
        if (!File.Exists(NewsStatePath)) return false;
        try
        {
            var st = JsonSerializer.Deserialize<NewsPatchState>(File.ReadAllText(NewsStatePath), JsonOpts);
            return st is { Applied: true, PatchedCount: > 0 };
        }
        catch { return false; }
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
            if (!File.Exists(NewsStatePath)) return;
            var st = JsonSerializer.Deserialize<NewsPatchState>(File.ReadAllText(NewsStatePath), JsonOpts);
            int restored = 0;
            if (st != null)
            {
                foreach (var (filePath, bakSha) in st.BackupShaByPath)
                {
                    var bakFile = Path.Combine(BackupDir, bakSha);
                    if (File.Exists(bakFile) && File.Exists(filePath))
                    {
                        File.Copy(bakFile, filePath, true);
                        restored++;
                    }
                }
                st.Applied = false;
                st.PatchedCount = 0;
                File.WriteAllText(NewsStatePath, JsonSerializer.Serialize(st, JsonOpts));
            }
            onLog($"คืนค่าแคชประกาศข่าวต้นฉบับเรียบร้อย ({restored} ไฟล์)");
            return;
        }

        var cacheDir = GetNewsCacheDir();
        if (!Directory.Exists(cacheDir))
            throw new InvalidOperationException("ยังไม่พบแคชประกาศข่าวในเครื่อง กรุณาเข้าเกมและเปิดหน้าประกาศข่าวอย่างน้อย 1 ครั้ง แล้วปิดเกมมากดเปิดใช้งานอีกครั้ง");

        using var resStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(NewsCatalogResourceName)
                              ?? throw new InvalidOperationException("ไม่พบฐานข้อมูลประกาศข่าวภาษาไทยในตัวแอป");
        var catalog = JsonSerializer.Deserialize<NewsThaiCatalog>(resStream, JsonOpts)
                      ?? throw new InvalidDataException("ข้อมูลประกาศข่าวภาษาไทยไม่ถูกต้อง");

        var bySha = new Dictionary<string, NewsArticleSpec>(StringComparer.OrdinalIgnoreCase);
        foreach (var a in catalog.Articles)
            if (!string.IsNullOrEmpty(a.SourceSha256))
                bySha.TryAdd(a.SourceSha256, a);
        var state = File.Exists(NewsStatePath)
            ? (JsonSerializer.Deserialize<NewsPatchState>(File.ReadAllText(NewsStatePath), JsonOpts) ?? new NewsPatchState())
            : new NewsPatchState();

        int patched = 0;
        foreach (var file in Directory.GetFiles(cacheDir, "*", SearchOption.AllDirectories))
        {
            if (string.Equals(Path.GetFileName(file), "Library", StringComparison.OrdinalIgnoreCase))
                continue;
            try
            {
                var raw = File.ReadAllBytes(file);
                if (state.BackupShaByPath.TryGetValue(file, out var prevBakSha))
                {
                    var prevBak = Path.Combine(BackupDir, prevBakSha);
                    if (File.Exists(prevBak)) raw = File.ReadAllBytes(prevBak);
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
                patched++;
            }
            catch { }
        }

        if (patched == 0)
            throw new InvalidOperationException("ยังไม่พบแคชประกาศข่าวภาษาญี่ปุ่นในเครื่อง กรุณาเข้าเกมและเปิดหน้าประกาศข่าวอย่างน้อย 1 ครั้ง แล้วปิดเกมมากดเปิดใช้งานอีกครั้ง");

        state.Applied = true;
        state.PatchedCount += patched;
        File.WriteAllText(NewsStatePath, JsonSerializer.Serialize(state, JsonOpts));
        onLog($"แปลประกาศข่าวในเกมเป็นภาษาไทยเรียบร้อยแล้ว ({patched} บทความ)");
    }
}
