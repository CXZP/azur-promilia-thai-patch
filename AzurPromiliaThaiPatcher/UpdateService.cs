using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace AzurPromiliaThaiPatcher;

public sealed class UpdateCheckResult
{
    public bool Success { get; set; }
    public bool UpdateAvailable { get; set; }
    public string CurrentVersion { get; set; } = "";
    public string LatestVersion { get; set; } = "";
    public string ReleaseName { get; set; } = "";
    public string ReleaseNotes { get; set; } = "";
    public string ReleasePageUrl { get; set; } = "";
    public string? ExeDownloadUrl { get; set; }
    public string? ChecksumDownloadUrl { get; set; }
    public long ExeSizeBytes { get; set; }
    public string? ErrorMessage { get; set; }
}

public sealed class UpdateService
{
    public const string RepoOwner = "CXZP";
    public const string RepoName = "azur-promilia-thai-patch";
    private const string LatestReleaseApi = $"https://api.github.com/repos/{RepoOwner}/{RepoName}/releases/latest";

    private static readonly HttpClient Http = CreateHttpClient();

    private static HttpClient CreateHttpClient()
    {
        var c = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        c.DefaultRequestHeaders.UserAgent.ParseAdd($"AzurPromiliaThaiPatcher/{GetCurrentVersionString()}");
        c.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return c;
    }

    public static Version GetCurrentVersion()
    {
        var v = Assembly.GetExecutingAssembly().GetName().Version;
        return v != null ? new Version(v.Major, v.Minor, Math.Max(0, v.Build)) : new Version(2, 2, 0);
    }

    public static string GetCurrentVersionString()
    {
        var v = GetCurrentVersion();
        return $"{v.Major}.{v.Minor}.{v.Build}";
    }

    private static Version? ParseTagVersion(string? tag)
    {
        if (string.IsNullOrWhiteSpace(tag)) return null;
        var clean = tag.Trim().TrimStart('v', 'V');
        int dash = clean.IndexOf('-');
        if (dash > 0) clean = clean[..dash];
        if (!Version.TryParse(clean, out var parsed)) return null;
        return new Version(parsed.Major, parsed.Minor, Math.Max(0, parsed.Build));
    }

    public async Task<UpdateCheckResult> CheckForUpdateAsync(CancellationToken ct = default)
    {
        var curVer = GetCurrentVersion();
        var res = new UpdateCheckResult { CurrentVersion = GetCurrentVersionString() };

        try
        {
            using var resp = await Http.GetAsync(LatestReleaseApi, ct);
            if (resp.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                res.Success = true;
                res.UpdateAvailable = false;
                res.LatestVersion = res.CurrentVersion;
                return res;
            }
            resp.EnsureSuccessStatusCode();

            var json = await resp.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var tag = root.TryGetProperty("tag_name", out var tp) ? (tp.GetString() ?? "") : "";
            var latestVer = ParseTagVersion(tag);
            res.LatestVersion = latestVer != null ? $"{latestVer.Major}.{latestVer.Minor}.{latestVer.Build}" : tag;
            res.ReleaseName = root.TryGetProperty("name", out var np) ? (np.GetString() ?? tag) : tag;
            res.ReleaseNotes = root.TryGetProperty("body", out var bp) ? (bp.GetString() ?? "") : "";
            res.ReleasePageUrl = root.TryGetProperty("html_url", out var hp) ? (hp.GetString() ?? "") : "";

            if (root.TryGetProperty("assets", out var assets) && assets.ValueKind == JsonValueKind.Array)
            {
                foreach (var a in assets.EnumerateArray())
                {
                    var name = a.TryGetProperty("name", out var an) ? (an.GetString() ?? "") : "";
                    var url = a.TryGetProperty("browser_download_url", out var au) ? au.GetString() : null;
                    if (string.Equals(name, "AzurPromiliaThaiPatcher.exe", StringComparison.OrdinalIgnoreCase))
                    {
                        res.ExeDownloadUrl = url;
                        if (a.TryGetProperty("size", out var sz)) res.ExeSizeBytes = sz.GetInt64();
                    }
                    else if (string.Equals(name, "SHA256SUMS.txt", StringComparison.OrdinalIgnoreCase))
                    {
                        res.ChecksumDownloadUrl = url;
                    }
                }
            }

            res.Success = true;
            res.UpdateAvailable = latestVer != null && latestVer > curVer && !string.IsNullOrEmpty(res.ExeDownloadUrl);
            return res;
        }
        catch (Exception ex)
        {
            res.Success = false;
            res.ErrorMessage = ex.Message;
            return res;
        }
    }

    public async Task DownloadAndRestartAsync(UpdateCheckResult info, Action<int, string> onProgress, Action<string> onLog, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(info.ExeDownloadUrl))
            throw new InvalidOperationException("ไม่พบลิงก์ดาวน์โหลด AzurPromiliaThaiPatcher.exe ใน Release นี้");

        var currentExe = Environment.ProcessPath;
        if (string.IsNullOrWhiteSpace(currentExe) || !File.Exists(currentExe))
            throw new InvalidOperationException("ไม่สามารถระบุตำแหน่งไฟล์ตัวแอปปัจจุบันได้");

        var stagingPath = currentExe + ".update.tmp";
        var backupExe = currentExe + ".prev.bak";

        onLog($"เริ่มดาวน์โหลดอัปเดตเวอร์ชัน v{info.LatestVersion}...");
        onProgress(5, $"กำลังดาวน์โหลด v{info.LatestVersion}...");

        using (var dlClient = new HttpClient { Timeout = TimeSpan.FromMinutes(10) })
        {
            dlClient.DefaultRequestHeaders.UserAgent.ParseAdd($"AzurPromiliaThaiPatcher/{GetCurrentVersionString()}");

            string? expectedSha = null;
            if (!string.IsNullOrWhiteSpace(info.ChecksumDownloadUrl))
            {
                try
                {
                    var sumText = await dlClient.GetStringAsync(info.ChecksumDownloadUrl, ct);
                    foreach (var line in sumText.Split('\n', StringSplitOptions.RemoveEmptyEntries))
                    {
                        var parts = line.Trim().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 2 && parts[1].EndsWith("AzurPromiliaThaiPatcher.exe", StringComparison.OrdinalIgnoreCase))
                        {
                            expectedSha = parts[0].Trim().ToLowerInvariant();
                            break;
                        }
                    }
                }
                catch { }
            }

            using var resp = await dlClient.GetAsync(info.ExeDownloadUrl, HttpCompletionOption.ResponseHeadersRead, ct);
            resp.EnsureSuccessStatusCode();
            long total = resp.Content.Headers.ContentLength ?? info.ExeSizeBytes;

            await using (var src = await resp.Content.ReadAsStreamAsync(ct))
            await using (var dst = new FileStream(stagingPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, true))
            {
                var buf = new byte[81920];
                long downloaded = 0;
                int read;
                while ((read = await src.ReadAsync(buf, ct)) > 0)
                {
                    await dst.WriteAsync(buf.AsMemory(0, read), ct);
                    downloaded += read;
                    if (total > 0)
                    {
                        int pct = 5 + (int)(downloaded * 85.0 / total);
                        onProgress(Math.Min(90, pct), $"กำลังดาวน์โหลด v{info.LatestVersion} ({downloaded / 1048576.0:F1} / {total / 1048576.0:F1} MB)");
                    }
                }
            }

            if (!string.IsNullOrEmpty(expectedSha))
            {
                onProgress(94, "กำลังตรวจสอบ SHA-256 ไฟล์อัปเดต...");
                var actualSha = PatchEngine.ComputeSha256(stagingPath);
                if (!string.Equals(actualSha, expectedSha, StringComparison.OrdinalIgnoreCase))
                {
                    try { File.Delete(stagingPath); } catch { }
                    throw new IOException("ตรวจสอบ SHA-256 ของไฟล์อัปเดตไม่ผ่าน ยกเลิกการติดตั้งอัปเดต");
                }
                onLog("ตรวจสอบ SHA-256 ไฟล์อัปเดตผ่านเรียบร้อย");
            }
        }

        onProgress(98, "กำลังสลับไฟล์และเปิดแอปใหม่...");
        onLog("ดาวน์โหลดเสร็จสิ้น กำลังแทนที่ไฟล์และเริ่มแอปใหม่...");

        var pid = Environment.ProcessId;
        var scriptPath = Path.Combine(Path.GetTempPath(), $"apth_swap_{pid}.cmd");
        var sb = new StringBuilder();
        sb.AppendLine("@echo off");
        sb.AppendLine(":wait");
        sb.AppendLine($"tasklist /FI \"PID eq {pid}\" 2>NUL | find /I \"{pid}\" >NUL");
        sb.AppendLine("if not errorlevel 1 (");
        sb.AppendLine("  timeout /t 1 /nobreak >NUL");
        sb.AppendLine("  goto wait");
        sb.AppendLine(")");
        sb.AppendLine($"move /Y \"{currentExe}\" \"{backupExe}\" >NUL 2>&1");
        sb.AppendLine($"move /Y \"{stagingPath}\" \"{currentExe}\" >NUL 2>&1");
        sb.AppendLine("if errorlevel 1 (");
        sb.AppendLine($"  move /Y \"{backupExe}\" \"{currentExe}\" >NUL 2>&1");
        sb.AppendLine(") else (");
        sb.AppendLine($"  del /F /Q \"{backupExe}\" >NUL 2>&1");
        sb.AppendLine(")");
        sb.AppendLine($"start \"\" \"{currentExe}\"");
        sb.AppendLine("del /F /Q \"%~f0\" >NUL 2>&1");

        File.WriteAllText(scriptPath, sb.ToString(), Encoding.Default);

        Process.Start(new ProcessStartInfo("cmd.exe", $"/c \"{scriptPath}\"")
        {
            CreateNoWindow = true,
            UseShellExecute = false,
            WindowStyle = ProcessWindowStyle.Hidden
        });
    }
}
