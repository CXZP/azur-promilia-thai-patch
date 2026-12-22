using System.Buffers.Binary;
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AzurPromiliaThaiPatcher;

/// <summary>The base pack a text pack was built on (text pack header "base").</summary>
public sealed class PackBaseRef
{
    [JsonPropertyName("base_id")] public string BaseId { get; set; } = "";
    [JsonPropertyName("data_len")] public long DataLen { get; set; }
    [JsonPropertyName("file")] public string File { get; set; } = "";
    [JsonPropertyName("size")] public long Size { get; set; }
    [JsonPropertyName("sha256")] public string Sha256 { get; set; } = "";
}

/// <summary>One downloadable piece in thai-channel.json.</summary>
public sealed class ChannelPiece
{
    [JsonPropertyName("file")] public string File { get; set; } = "";
    [JsonPropertyName("version")] public string Version { get; set; } = "";
    [JsonPropertyName("sha256")] public string Sha256 { get; set; } = "";
    [JsonPropertyName("size")] public long Size { get; set; }
    [JsonPropertyName("url")] public string Url { get; set; } = "";
}

/// <summary>thai-channel.json on the repo's main branch: what the current Thai packs are and where to get them.</summary>
public sealed class ThaiChannel
{
    [JsonPropertyName("format")] public int Format { get; set; }
    [JsonPropertyName("min_patcher")] public string MinPatcher { get; set; } = "";
    [JsonPropertyName("game_build")] public string GameBuild { get; set; } = "";
    [JsonPropertyName("payload_id")] public string PayloadId { get; set; } = "";
    [JsonPropertyName("packs")] public Dictionary<string, ChannelPiece> Packs { get; set; } = new();
}

/// <summary>The base pack's data followed by the text pack's data, read as one payload: entry offsets below the
/// base data length point into ThaiFontsBase.bin, the rest into ThaiTextPack.bin. The header is the text pack's.</summary>
internal sealed class SplitPayloadStream : Stream
{
    private readonly FileStream _base, _text;
    private readonly long _baseStart, _baseLen, _textStart, _textLen;
    private long _pos;
    public EmbeddedPayloadHeader Header { get; }
    public string BasePath { get; }
    public string TextPath { get; }

    public SplitPayloadStream(string basePath, long baseStart, string textPath, long textStart, EmbeddedPayloadHeader header)
    {
        BasePath = basePath; TextPath = textPath; Header = header;
        _base = new FileStream(basePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        _text = new FileStream(textPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        _baseStart = baseStart; _baseLen = _base.Length - baseStart;
        _textStart = textStart; _textLen = _text.Length - textStart;
    }

    public override bool CanRead => true;
    public override bool CanSeek => true;
    public override bool CanWrite => false;
    public override long Length => _baseLen + _textLen;
    public override long Position { get => _pos; set => _pos = value; }

    public override int Read(byte[] buffer, int offset, int count)
    {
        int total = 0;
        while (count > 0 && _pos < Length)
        {
            FileStream f; long at, left;
            if (_pos < _baseLen) { f = _base; at = _baseStart + _pos; left = _baseLen - _pos; }
            else { f = _text; at = _textStart + (_pos - _baseLen); left = Length - _pos; }
            f.Position = at;
            int n = f.Read(buffer, offset, (int)Math.Min(count, left));
            if (n <= 0) break;
            _pos += n; offset += n; count -= n; total += n;
        }
        return total;
    }

    public override long Seek(long offset, SeekOrigin origin) =>
        _pos = origin switch { SeekOrigin.Begin => offset, SeekOrigin.Current => _pos + offset, _ => Length + offset };

    public override void Flush() { }
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

    protected override void Dispose(bool disposing)
    {
        if (disposing) { _base.Dispose(); _text.Dispose(); }
        base.Dispose(disposing);
    }
}

/// <summary>
/// The Thai patch as separate packs (ThaiFontsBase.bin, ThaiTextPack.bin, ThaiWikiPack.zip) listed in thai-channel.json.
/// Where packs come from, first match wins: files next to the app (offline use, hand testing), then the channel's
/// pieces kept in %LOCALAPPDATA%\AzurPromiliaThaiPatcher\packs (a piece is downloaded only when its SHA-256 differs
/// from the copy there), then a single ThaiPatchPayload.bin from older releases.
/// </summary>
public static class ThaiPacks
{
    public const string BaseFile = "ThaiFontsBase.bin";
    public const string TextFile = "ThaiTextPack.bin";
    public const string WikiFile = "ThaiWikiPack.zip";
    public const string ChannelFile = "thai-channel.json";
    private const string BaseMagic = "APTB0001", TextMagic = "APTT0001";

    /// <summary>The channel; a plain path also works (tests). Null or empty: no network.</summary>
    internal static string? ChannelUrl =
        $"https://raw.githubusercontent.com/{UpdateService.RepoOwner}/{UpdateService.RepoName}/main/{ChannelFile}";
    internal static string? PacksDirOverride;   // test hooks
    internal static string? AppDirOverride;     // test hooks

    public static string PacksDir => PacksDirOverride ?? Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AzurPromiliaThaiPatcher", "packs");
    private static string AppDir => AppDirOverride ?? AppContext.BaseDirectory;
    private static string[] Dirs => new[] { AppDir, PacksDir };

    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };

    /// <summary>A pack's JSON header and where its data starts; null when the file isn't that kind of pack.</summary>
    private static (byte[] Header, long DataStart)? ReadHeader(string path, string magic)
    {
        try
        {
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            var head = new byte[12];
            if (fs.Read(head, 0, 12) < 12 || Encoding.ASCII.GetString(head, 0, 8) != magic) return null;
            int n = BinaryPrimitives.ReadInt32LittleEndian(head.AsSpan(8));
            if (n <= 0 || n > 64 << 20) return null;
            var hb = new byte[n];
            fs.ReadExactly(hb);
            return (hb, 12L + n);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }
    }

    private static string? BaseIdOf(string path) =>
        ReadHeader(path, BaseMagic) is { } h && JsonDocument.Parse(h.Header).RootElement.TryGetProperty("base_id", out var b) ? b.GetString() : null;

    /// <summary>The first text pack that has its base pack at hand, as one payload stream; null when there is none.</summary>
    internal static SplitPayloadStream? OpenSplit()
    {
        foreach (var dir in Dirs)
        {
            var tp = Path.Combine(dir, TextFile);
            if (!File.Exists(tp) || ReadHeader(tp, TextMagic) is not { } th) continue;
            var header = JsonSerializer.Deserialize<EmbeddedPayloadHeader>(th.Header, Json);
            if (header?.Base is not { } bref) continue;
            foreach (var bdir in Dirs)
            {
                var bp = Path.Combine(bdir, BaseFile);
                if (!File.Exists(bp) || ReadHeader(bp, BaseMagic) is not { } bh) continue;
                if (!string.Equals(BaseIdOf(bp), bref.BaseId, StringComparison.OrdinalIgnoreCase)) continue;
                if (new FileInfo(bp).Length - bh.DataStart != bref.DataLen) continue;
                return new SplitPayloadStream(bp, bh.DataStart, tp, th.DataStart, header);
            }
        }
        return null;
    }

    public static bool SplitAvailable { get { using var s = OpenSplit(); return s != null; } }

    /// <summary>Where the packs in use are, for the paths tab: "next to the app" or the cache folder.</summary>
    public static string? SplitSourceDir { get { using var s = OpenSplit(); return s == null ? null : Path.GetDirectoryName(s.TextPath); } }

    private static async Task<byte[]> FetchAsync(string url, CancellationToken ct)
    {
        if (!url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            return await File.ReadAllBytesAsync(url.StartsWith("file:", StringComparison.OrdinalIgnoreCase) ? new Uri(url).LocalPath : url, ct);
        using var http = NewClient(TimeSpan.FromSeconds(15));
        return await http.GetByteArrayAsync(url, ct);
    }

    private static HttpClient NewClient(TimeSpan timeout)
    {
        var c = new HttpClient { Timeout = timeout };
        c.DefaultRequestHeaders.UserAgent.ParseAdd($"AzurPromiliaThaiPatcher/{UpdateService.GetCurrentVersionString()}");
        return c;
    }

    /// <summary>thai-channel.json, or null when it can't be read (offline, not published yet).</summary>
    public static async Task<ThaiChannel?> FetchChannelAsync(CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(ChannelUrl)) return null;
        try
        {
            var ch = JsonSerializer.Deserialize<ThaiChannel>(await FetchAsync(ChannelUrl, ct), Json);
            return ch is { Format: 1 } ? ch : null;
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or IOException or JsonException or UriFormatException) { return null; }
    }

    /// <summary>True when this app is too old for the channel's packs.</summary>
    public static bool AppTooOld(ThaiChannel ch) =>
        UpdateService.ParseTagVersion(ch.MinPatcher) is { } min && UpdateService.GetCurrentVersion() < min;

    private static bool CachedMatches(ChannelPiece p)
    {
        var f = Path.Combine(PacksDir, p.File);
        return File.Exists(f) && new FileInfo(f).Length == p.Size &&
               string.Equals(PatchEngine.CachedSha256(f), p.Sha256, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>The channel's install pieces (base, text) whose cached copy is missing or has another SHA-256.</summary>
    public static List<ChannelPiece> PiecesToDownload(ThaiChannel ch) =>
        new[] { "base", "text" }.Where(ch.Packs.ContainsKey).Select(k => ch.Packs[k]).Where(p => !CachedMatches(p)).ToList();

    /// <summary>True when a text pack next to the app pairs with a base pack: those are used as they are.</summary>
    public static bool UsingPacksNextToApp => LocalSplitNextToApp();

    private static bool LocalSplitNextToApp()
    {
        using var s = OpenSplit();
        return s != null && string.Equals(Path.GetFullPath(Path.GetDirectoryName(s.TextPath)!).TrimEnd('\\'),
            Path.GetFullPath(AppDir).TrimEnd('\\'), StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Makes the install packs ready: next-to-app packs as they are; otherwise the channel's base and text pieces, each
    /// downloaded only when the cached copy's SHA-256 differs. Without the channel the cached packs are used.
    /// Returns false when no split packs are available (the caller may fall back to a single ThaiPatchPayload.bin).
    /// </summary>
    public static async Task<bool> SyncAsync(Action<int, string> onProgress, Action<string> onLog, CancellationToken ct = default)
    {
        if (LocalSplitNextToApp()) { onLog("ใช้แพ็กภาษาไทยที่วางไว้ข้างตัวแอป"); return true; }
        onProgress(2, "กำลังตรวจแพ็กภาษาไทยล่าสุด (thai-channel.json)...");
        var ch = await FetchChannelAsync(ct);
        if (ch == null)
        {
            if (SplitAvailable) { onLog("เชื่อมต่อ GitHub ไม่ได้ — ใช้แพ็กภาษาไทยที่โหลดไว้ในเครื่อง"); return true; }
            return false;
        }
        if (AppTooOld(ch))
            throw new InvalidOperationException($"แพ็กภาษาไทยรุ่นล่าสุดต้องใช้แอป v{ch.MinPatcher} ขึ้นไป — กดปุ่มตรวจอัปเดตมุมขวาบนเพื่ออัปเดตแอปก่อน");
        var need = PiecesToDownload(ch);
        foreach (var key in new[] { "base", "text" })
            if (ch.Packs.TryGetValue(key, out var p) && !need.Contains(p))
                onLog($"{p.File}: มีรุ่นล่าสุดในเครื่องแล้ว (SHA-256 ตรง) ไม่ต้องโหลดซ้ำ");
        long total = need.Sum(p => p.Size), done = 0;
        foreach (var p in need)
        {
            await DownloadPieceAsync(p, (got) => onProgress(5 + (int)(85.0 * (done + got) / Math.Max(1, total)),
                $"กำลังดาวน์โหลด {p.File} ({(done + got) / 1048576.0:F1} / {total / 1048576.0:F1} MB)"), ct);
            done += p.Size;
            onLog($"ดาวน์โหลด {p.File} ({p.Size / 1048576.0:F1} MB, รุ่น {p.Version}) และตรวจ SHA-256 แล้ว");
        }
        if (!SplitAvailable)
            throw new InvalidDataException("แพ็กข้อความกับแพ็กฟอนต์ที่ได้มาไม่ใช่ชุดเดียวกัน — ลองกดติดตั้งอีกครั้ง");
        // the single payload older versions downloaded is not needed any more
        try
        {
            if (File.Exists(PatchEngine.CachedPayloadPath)) { File.Delete(PatchEngine.CachedPayloadPath); onLog("ลบ ThaiPatchPayload.bin ก้อนเดิมที่แคชไว้ (ใช้แพ็กแยกแทนแล้ว)"); }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        return true;
    }

    /// <summary>Downloads one piece into the packs folder: staged, checked against the channel's size and SHA-256.</summary>
    private static async Task DownloadPieceAsync(ChannelPiece p, Action<long> onBytes, CancellationToken ct)
    {
        Directory.CreateDirectory(PacksDir);
        var target = Path.Combine(PacksDir, p.File);
        var staging = target + ".download.tmp";
        if (!p.Url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            await File.WriteAllBytesAsync(staging, await FetchAsync(p.Url, ct), ct);
        else
        {
            using var http = NewClient(TimeSpan.FromMinutes(20));
            using var resp = await http.GetAsync(p.Url, HttpCompletionOption.ResponseHeadersRead, ct);
            resp.EnsureSuccessStatusCode();
            await using var src = await resp.Content.ReadAsStreamAsync(ct);
            await using var dst = new FileStream(staging, FileMode.Create, FileAccess.Write, FileShare.None, 131072, true);
            var buf = new byte[131072];
            long got = 0; int n;
            while ((n = await src.ReadAsync(buf, ct)) > 0)
            {
                await dst.WriteAsync(buf.AsMemory(0, n), ct);
                got += n; onBytes(got);
            }
        }
        string sha;
        await using (var fs = File.OpenRead(staging)) sha = Convert.ToHexString(await SHA256.HashDataAsync(fs, ct)).ToLowerInvariant();
        if (new FileInfo(staging).Length != p.Size || !string.Equals(sha, p.Sha256, StringComparison.OrdinalIgnoreCase))
        {
            File.Delete(staging);
            throw new InvalidDataException($"{p.File} ที่ดาวน์โหลดมาไม่ผ่านการตรวจ SHA-256 (คาดหวัง {p.Sha256[..12]}… ได้ {sha[..12]}…)");
        }
        File.Move(staging, target, overwrite: true);
    }

    /// <summary>The Local Wiki zip to open: one next to the app; otherwise the channel's (downloaded when the cached
    /// copy differs); without the channel the cached one. Null when there is none (older packs carried it inside).</summary>
    public static async Task<(string Path, string Sha256)?> EnsureWikiAsync(Action<int, string> onProgress, Action<string> onLog, CancellationToken ct = default)
    {
        var local = Path.Combine(AppDir, WikiFile);
        if (File.Exists(local)) return (local, PatchEngine.CachedSha256(local));
        var cached = Path.Combine(PacksDir, WikiFile);
        var ch = await FetchChannelAsync(ct);
        if (ch != null && ch.Packs.TryGetValue("wiki", out var w))
        {
            if (!CachedMatches(w))
            {
                await DownloadPieceAsync(w, got => onProgress(2 + (int)(90.0 * got / Math.Max(1, w.Size)),
                    $"กำลังดาวน์โหลด Local Wiki ({got / 1048576.0:F1} / {w.Size / 1048576.0:F1} MB)"), ct);
                onLog($"ดาวน์โหลด {WikiFile} ({w.Size / 1048576.0:F1} MB, รุ่น {w.Version}) และตรวจ SHA-256 แล้ว");
            }
            return (cached, w.Sha256);
        }
        return File.Exists(cached) ? (cached, PatchEngine.CachedSha256(cached)) : null;
    }
}
