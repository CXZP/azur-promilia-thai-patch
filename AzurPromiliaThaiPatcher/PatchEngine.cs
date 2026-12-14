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
    [JsonPropertyName("payload_id")] public string PayloadId { get; set; } = "";
    [JsonPropertyName("built_at")] public string BuiltAt { get; set; } = "";
    [JsonPropertyName("entries")] public List<EmbeddedPayloadEntry> Entries { get; set; } = new();
    /// <summary>Local Wiki (story_reader.html) packed outside the game entries; null in older payloads.</summary>
    [JsonPropertyName("wiki")] public EmbeddedWikiBlob? Wiki { get; set; }
}

public sealed class EmbeddedWikiBlob
{
    [JsonPropertyName("format")] public string Format { get; set; } = "";
    [JsonPropertyName("payload_offset")] public long PayloadOffset { get; set; }
    [JsonPropertyName("payload_len")] public int PayloadLen { get; set; }
    [JsonPropertyName("size")] public long Size { get; set; }
    [JsonPropertyName("sha256")] public string Sha256 { get; set; } = "";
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

    private static string WikiDir =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AzurPromiliaThaiPatcher", "wiki");

    /// <summary>True when a local payload exists (next to the app or in the cache).</summary>
    public static bool HasLocalPayload => FindExternalPayloadPath() != null;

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
        if (w == null || w.Format != "zip") return null;
        var dir = WikiDir;
        var page = Path.Combine(dir, "story_reader.html");
        var stamp = Path.Combine(dir, ".version");
        if (File.Exists(page) && File.Exists(stamp) &&
            string.Equals(File.ReadAllText(stamp).Trim(), w.Sha256, StringComparison.OrdinalIgnoreCase))
            return page;

        var bytes = new byte[w.PayloadLen];
        s.Seek(dataStart + w.PayloadOffset, SeekOrigin.Begin);
        s.ReadExactly(bytes);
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

    private static readonly Dictionary<string, (long Len, DateTime Mtime, string Sha)> ShaCache = new(StringComparer.OrdinalIgnoreCase);

    private static string CachedSha256(string path)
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
            PayloadId = header.PayloadId,
            PayloadLabel = header.BuildLabel,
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

    public List<string> GetLegacyLeftovers(string gameDir)
    {
        var list = new List<string>();
        try { if (LegacyBootKeysDiffer(gameDir)) list.Add("boot.config"); } catch { }
        try
        {
            var bak = LoadTaaBackup();
            if (bak != null)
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
        if (bootBak != null && File.Exists(bootPath))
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
        if (bootBak != null || File.Exists(BootBackupStatePath))
            try { File.Delete(BootBackupStatePath); } catch { }

        onProgress(50, "กำลังคืนค่า TAA...");
        var taa = LoadTaaBackup();
        if (taa != null)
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

    /// <summary>Number of announcements the embedded Thai news catalog covers.</summary>
    public static int NewsArticleCount
    {
        get
        {
            if (_newsArticleCount is int n) return n;
            try
            {
                using var s = Assembly.GetExecutingAssembly().GetManifestResourceStream(NewsCatalogResourceName);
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

        using var resStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(NewsCatalogResourceName)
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
