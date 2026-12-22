using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Forms = System.Windows.Forms;
using MediaColor = System.Windows.Media.Color;

namespace AzurPromiliaThaiPatcher;

public partial class MainWindow : Window
{
    private readonly PatchEngine _engine = new();
    private readonly UpdateService _updater = new();
    private AppConfig _config;
    private LangStatusResult _lastStatus = new();
    private UpdateCheckResult? _latestUpdate;
    private bool _isBusy;
    private TaskCompletionSource<bool>? _modalTcs;

    private Task<bool> ShowModalAsync(string title, string message, string kind = "info", bool isConfirm = false, string okText = "ตกลง", string cancelText = "ยกเลิก")
    {
        _modalTcs?.TrySetResult(false);
        var tcs = new TaskCompletionSource<bool>();
        _modalTcs = tcs;

        Dispatcher.Invoke(() =>
        {
            ModalTitle.Text = title;
            ModalMessage.Text = message;
            BtnModalOk.Content = okText;
            BtnModalCancel.Content = cancelText;
            BtnModalCancel.Visibility = isConfirm ? Visibility.Visible : Visibility.Collapsed;
            ModalIconDot.Fill = kind switch
            {
                "success" => BrushFromHex("#27B06B"),
                "warning" => BrushFromHex("#E69A28"),
                "error"   => BrushFromHex("#E05344"),
                _         => BrushFromHex("#5294E2"),
            };
            ModalOverlay.Visibility = Visibility.Visible;
        });
        return tcs.Task;
    }

    private void BtnModalOk_Click(object sender, RoutedEventArgs e)
    {
        ModalOverlay.Visibility = Visibility.Collapsed;
        _modalTcs?.TrySetResult(true);
    }

    private void BtnModalCancel_Click(object sender, RoutedEventArgs e)
    {
        ModalOverlay.Visibility = Visibility.Collapsed;
        _modalTcs?.TrySetResult(false);
    }

    public MainWindow()
    {
        InitializeComponent();
        _config = _engine.LoadConfig();
        _engine.SaveConfig(_config);
        RefreshAll(logCheck: true);
        _ = CheckUpdateSilentlyAsync();
    }

    private async Task CheckUpdateSilentlyAsync()
    {
        var res = await _updater.CheckForUpdateAsync();
        if (res.Success && res.UpdateAvailable)
        {
            _latestUpdate = res;
            Dispatcher.Invoke(() =>
            {
                BtnCheckUpdate.Content = $"มีอัปเดต v{res.LatestVersion}";
                BtnCheckUpdate.Foreground = BrushFromHex("#FFF4C2");
            });
            AppendJournal($"พบเวอร์ชันใหม่ v{res.LatestVersion} (ปัจจุบัน v{res.CurrentVersion}) — กดปุ่มมุมขวาบนเพื่ออัปเดต");
        }
        if (await PackUpdateTextAsync() is { } packMsg) AppendJournal(packMsg + " — กดติดตั้งเพื่อโหลดและติดตั้ง");
    }

    /// <summary>What the channel has that this computer doesn't (null when nothing, or offline / app too old).</summary>
    private static async Task<string?> PackUpdateTextAsync()
    {
        return await Task.Run(async () =>
        {
            if (ThaiPacks.UsingPacksNextToApp) return null;
            var ch = await ThaiPacks.FetchChannelAsync();
            if (ch == null || ThaiPacks.AppTooOld(ch)) return null;
            var need = ThaiPacks.PiecesToDownload(ch);   // hashes the cached packs (once per file version)
            return need.Count == 0 ? null
                : "มีแพ็กภาษาไทยใหม่: " + string.Join(", ", need.Select(p => $"{p.File} {p.Size / 1048576.0:F1} MB (รุ่น {p.Version})"));
        });
    }

    private async void BtnCheckUpdate_Click(object sender, RoutedEventArgs e)
    {
        if (_isBusy) return;
        SetBusy(true);
        try
        {
            SetProgress(30, "กำลังตรวจสอบอัปเดตจาก GitHub Releases...");
            var res = await _updater.CheckForUpdateAsync();
            SetProgress(0, "", visible: false);

            if (!res.Success)
            {
                AppendJournal($"ตรวจสอบอัปเดตไม่สำเร็จ: {res.ErrorMessage}");
                await ShowModalAsync("ตรวจสอบอัปเดตไม่สำเร็จ", $"ไม่สามารถเชื่อมต่อ GitHub ได้ในขณะนี้\n{res.ErrorMessage}", kind: "warning");
                return;
            }

            _latestUpdate = res;
            if (!res.UpdateAvailable)
            {
                BtnCheckUpdate.Content = $"v{res.CurrentVersion} · ล่าสุดแล้ว";
                AppendJournal($"ตัวแอปเป็นเวอร์ชันล่าสุดแล้ว (v{res.CurrentVersion})");
                // the Thai packs update on their own (a wording fix is a new ThaiTextPack.bin, same app)
                SetProgress(60, "กำลังตรวจแพ็กภาษาไทย...");
                var packMsg = await PackUpdateTextAsync();
                SetProgress(0, "", visible: false);
                if (packMsg != null)
                {
                    AppendJournal(packMsg);
                    if (await ShowModalAsync("มีแพ็กภาษาไทยใหม่", $"แอปเป็นรุ่นล่าสุดแล้ว (v{res.CurrentVersion})\n{packMsg}\n\nโหลดเฉพาะชิ้นที่เปลี่ยนตอนนี้เลยหรือไม่? (โหลดแล้วกดติดตั้งเพื่อใช้)",
                            kind: "info", isConfirm: true, okText: "โหลดตอนนี้"))
                    {
                        await Task.Run(() => ThaiPacks.SyncAsync((p, t) => SetProgress(p, t), AppendJournal));
                        RefreshAll();
                    }
                    return;
                }
                await ShowModalAsync("เป็นเวอร์ชันล่าสุดแล้ว", $"คุณกำลังใช้งานเวอร์ชันล่าสุดอยู่แล้ว (v{res.CurrentVersion}) และแพ็กภาษาไทยเป็นรุ่นล่าสุด", kind: "success");
                return;
            }

            BtnCheckUpdate.Content = $"มีอัปเดต v{res.LatestVersion}";
            BtnCheckUpdate.Foreground = BrushFromHex("#FFF4C2");

            var notes = string.IsNullOrWhiteSpace(res.ReleaseNotes)
                ? ""
                : "\n\nรายละเอียด:\n" + (res.ReleaseNotes.Length > 360 ? res.ReleaseNotes[..360] + "..." : res.ReleaseNotes);
            var msg = $"พบเวอร์ชันใหม่ v{res.LatestVersion} (ปัจจุบัน v{res.CurrentVersion}){notes}\n\nต้องการดาวน์โหลดและเปิดแอปใหม่ตอนนี้เลยหรือไม่?";

            if (await ShowModalAsync($"พบอัปเดต v{res.LatestVersion}", msg, kind: "info", isConfirm: true, okText: "อัปเดตและเปิดใหม่"))
            {
                await _updater.DownloadAndRestartAsync(res, (p, t) => SetProgress(p, t), AppendJournal);
                System.Windows.Application.Current.Shutdown();
            }
        }
        catch (Exception ex)
        {
            AppendJournal($"อัปเดตไม่สำเร็จ: {ex.Message}");
            await ShowModalAsync("อัปเดตไม่สำเร็จ", ex.Message, kind: "error");
        }
        finally
        {
            SetProgress(0, "", visible: false);
            SetBusy(false);
        }
    }

    private void AppendJournal(string message)
    {
        Dispatcher.Invoke(() =>
        {
            var ts = DateTime.Now.ToString("HH:mm:ss");
            if (!string.IsNullOrEmpty(TxtJournal.Text))
                TxtJournal.AppendText("\r\n");
            TxtJournal.AppendText($"[{ts}] {message}\r\n");
            TxtJournal.ScrollToEnd();
        });
    }

    private void SetProgress(int pct, string label, bool visible = true)
    {
        Dispatcher.Invoke(() =>
        {
            ProgressPanel.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
            PrgBar.Value = Math.Clamp(pct, 0, 100);
            TxtProgressLabel.Text = label;
            TxtProgressPct.Text = visible ? $"{pct}%" : "";
        });
    }

    private void SetBusy(bool busy)
    {
        _isBusy = busy;
        Dispatcher.Invoke(() =>
        {
            bool en = !busy;
            BtnApplyThai.IsEnabled = en;
            BtnRestoreJp.IsEnabled = en;
            BtnOpenCpdd.IsEnabled = en;
            BtnThaiNews.IsEnabled = en;
            BtnCleanupLegacy.IsEnabled = en;
            BtnLaunchGame.IsEnabled = en;
            BtnOpenWiki.IsEnabled = en;
            BtnOpenDirect.IsEnabled = en;
            BtnSetLauncher.IsEnabled = en;
            BtnAutoDetect.IsEnabled = en;
            BtnBrowseGame.IsEnabled = en;
            BtnUseEmbedded.IsEnabled = en;
            BtnBrowseModFolder.IsEnabled = en;
            BtnImportZip.IsEnabled = en;
            BtnCheckGame.IsEnabled = en;
            BtnCheckUpdate.IsEnabled = en;
            BtnRecoverPatch.IsEnabled = en;
            BtnSetCpdd.IsEnabled = en;
        });
    }

    private static SolidColorBrush BrushFromHex(string hex) =>
        new((MediaColor)System.Windows.Media.ColorConverter.ConvertFromString(hex));

    private void StyleToggleButton(System.Windows.Controls.Button btn, bool active)
    {
        btn.Content = active ? "เปิดอยู่" : "เปิดใช้งาน";
        btn.Style = (Style)FindResource(active ? "GameActivePill" : "GameActionPill");
    }

    private void RefreshAll(bool logCheck = false)
    {
        _lastStatus = _engine.InspectStatus(_config);

        // Paths tab live values
        TxtGamePath.Text = string.IsNullOrWhiteSpace(_config.GameRoot) ? "(ยังไม่ได้เลือกโฟลเดอร์เกม)" : _config.GameRoot;
        bool isEmbedded = PatchEngine.IsEmbeddedSource(_config.ThaiModRoot);
        TxtModSourcePath.Text = isEmbedded
            ? (ThaiPacks.SplitSourceDir is { } packDir
                ? $"แพ็กแยก ({_lastStatus.ModBuildLabel}) · {packDir}"
                : PatchEngine.IsPayloadAvailableLocally
                ? $"แพ็กเกจมาตรฐาน ({_lastStatus.ModBuildLabel})"
                : "ดาวน์โหลดอัตโนมัติจาก GitHub (แพ็กภาษาไทยตาม thai-channel.json)")
            : (string.IsNullOrWhiteSpace(_config.ThaiModRoot) ? "(ยังไม่ได้เลือก)" : _config.ThaiModRoot);
        BtnUseEmbedded.Visibility = (!isEmbedded && PatchEngine.HasEmbeddedPayload) ? Visibility.Visible : Visibility.Collapsed;

        TxtLauncherPath.Text = !string.IsNullOrWhiteSpace(_config.LauncherExe) && File.Exists(_config.LauncherExe)
            ? _config.LauncherExe
            : "ยังไม่พบ AZUPRO_JP_Gamelauncher.exe (กดตั้งค่า Launcher เพื่อระบุตำแหน่ง)";

        TxtCpddPath.Text = !string.IsNullOrWhiteSpace(_config.CpddExe) && File.Exists(_config.CpddExe)
            ? _config.CpddExe
            : "ยังไม่พบ AzurPromiliaEnglish.exe (กดตั้งค่า CPDD เพื่อระบุตำแหน่ง)";

        // Patch tab mod summary
        if (_lastStatus.ModFileCount > 0)
        {
            TxtModReady.Text = "ติดตั้งแพตช์ภาษาไทย";
            TxtModReady.Foreground = BrushFromHex("#23272F");
            var modName = isEmbedded
                ? "แพ็กเกจภาษาไทย (พร้อมติดตั้ง)"
                : Path.GetFileName(PatchEngine.NormPath(_config.ThaiModRoot));
            TxtModDetail.Text = $"{modName} · {_lastStatus.ModFileCount} ไฟล์ · {_lastStatus.ModBuildLabel}";
        }
        else if (isEmbedded)
        {
            TxtModReady.Text = "ติดตั้งแพตช์ภาษาไทย (โหลดจาก GitHub อัตโนมัติ)";
            TxtModReady.Foreground = BrushFromHex("#23272F");
            TxtModDetail.Text = "จะดาวน์โหลดแพ็กฟอนต์ (136 MB) และแพ็กคำแปล (4 MB) จาก GitHub พร้อมตรวจ SHA-256 เมื่อกดติดตั้ง";
        }
        else
        {
            TxtModReady.Text = "ยังไม่พบม็อดภาษาไทย";
            TxtModReady.Foreground = BrushFromHex("#9A4E0B");
            TxtModDetail.Text = "ไปที่แท็บ 'ตำแหน่งไฟล์' เพื่อเลือกโฟลเดอร์ม็อดหรือนำเข้าไฟล์ ZIP";
        }

        // Status Card
        TxtStatusTitle.Text = $"สถานะตัวเกม: {_lastStatus.Title}";
        TxtStatusBuild.Text = _lastStatus.BuildSummary;
        TxtStatusDetail.Text = _lastStatus.Detail;
        BtnRecoverPatch.Visibility = _lastStatus.HasInterruptedPatch ? Visibility.Visible : Visibility.Collapsed;

        switch (_lastStatus.Code)
        {
            case LangStatusCode.Thai:
                TxtStatusTitle.Foreground = BrushFromHex("#19603B");
                DotStatus.Fill = BrushFromHex("#229A5C");
                break;
            case LangStatusCode.Japanese:
                TxtStatusTitle.Foreground = BrushFromHex("#23272F");
                DotStatus.Fill = BrushFromHex("#6B7280");
                break;
            case LangStatusCode.EnglishCpdd:
                TxtStatusTitle.Foreground = BrushFromHex("#264A80");
                DotStatus.Fill = BrushFromHex("#3667B2");
                break;
            case LangStatusCode.Interrupted:
                TxtStatusTitle.Foreground = BrushFromHex("#A8331B");
                DotStatus.Fill = BrushFromHex("#D64527");
                break;
            default:
                TxtStatusTitle.Foreground = BrushFromHex("#9A4E0B");
                DotStatus.Fill = BrushFromHex("#D97706");
                break;
        }

        if (_lastStatus.PayloadOutdated)
        {
            TxtStatusTitle.Foreground = BrushFromHex("#9A4E0B");
            DotStatus.Fill = BrushFromHex("#D97706");
        }
        BtnApplyThai.Content = _lastStatus.PayloadOutdated ? "อัปเดต" : "ติดตั้ง";

        TxtBackupState.Text = _lastStatus.HasBackup
            ? "ไฟล์ต้นฉบับ JP ถูกสำรองไว้แล้ว (ตรวจสอบ SHA-256 ครบถ้วน)"
            : "ระบบจะสำรองไฟล์ต้นฉบับ JP ให้อัตโนมัติเมื่อกดติดตั้งภาษาไทย";

        // In-game news
        StyleToggleButton(BtnThaiNews, _lastStatus.ThaiNewsApplied);
        TxtNewsDetail.Text = _lastStatus.ThaiNewsApplied
            ? $"แปลแล้ว {_lastStatus.ThaiNewsCount} บทความในแคช · กดอีกครั้งเพื่อคืนต้นฉบับ"
            : $"มีคำแปล {PatchEngine.NewsArticleCount} บทความ · เปิดหน้าประกาศในเกมอย่างน้อย 1 ครั้งก่อน แล้วปิดเกม";

        // Leftovers from builds that shipped optional mods
        RowLegacy.Visibility = _lastStatus.LegacyLeftovers.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        TxtLegacyDetail.Text = _lastStatus.LegacyLeftovers.Count > 0
            ? $"พบ: {string.Join(" · ", _lastStatus.LegacyLeftovers)} — เวอร์ชันนี้ไม่มีม็อดเสริมแล้ว กดเพื่อคืนค่าเดิม"
            : "";

        if (logCheck)
        {
            AppendJournal($"ตรวจสอบสถานะตัวเกม: {_lastStatus.Title}");
        }
    }

    private async void BtnCheckGame_Click(object sender, RoutedEventArgs e)
    {
        if (_isBusy) return;
        RefreshAll();
        SetBusy(true);
        try
        {
            var (checkedCount, okCount, issues) = await Task.Run(() =>
                _engine.VerifyIntegrity(_config, (p, t) => SetProgress(p, t), AppendJournal));
            RefreshAll();
            if (issues.Count == 0 && checkedCount > 0)
            {
                await ShowModalAsync(
                    "ตรวจสอบความสมบูรณ์สำเร็จ",
                    $"ตรวจสอบ SHA-256 ผ่านครบ {okCount}/{checkedCount} ไฟล์\nสถานะปัจจุบัน: {_lastStatus.Title}",
                    kind: "success");
            }
            else if (issues.Count > 0)
            {
                await ShowModalAsync(
                    "พบความผิดปกติของไฟล์",
                    $"พบไฟล์ไม่ตรงตามค่า SHA-256 ({issues.Count} รายการ):\n\n" + string.Join("\n", issues),
                    kind: "warning");
            }
        }
        catch (Exception ex)
        {
            AppendJournal($"ข้อผิดพลาด: {ex.Message}");
            await ShowModalAsync("ตรวจสอบไม่สำเร็จ", ex.Message, kind: "error");
        }
        finally
        {
            SetProgress(0, "", visible: false);
            SetBusy(false);
        }
    }

    private async void BtnRecoverPatch_Click(object sender, RoutedEventArgs e)
    {
        if (_isBusy) return;
        SetBusy(true);
        try
        {
            await Task.Run(() => _engine.RecoverInterruptedPatch(_config, (p, t) => SetProgress(p, t), AppendJournal));
            RefreshAll();
            await ShowModalAsync("กู้คืนสำเร็จ", "กู้คืนไฟล์เกมจากการติดตั้งที่ค้างกลางทางเรียบร้อยแล้ว", kind: "success");
        }
        catch (Exception ex)
        {
            AppendJournal($"ข้อผิดพลาด: {ex.Message}");
            await ShowModalAsync("กู้คืนไม่สำเร็จ", ex.Message, kind: "error");
        }
        finally
        {
            SetProgress(0, "", visible: false);
            SetBusy(false);
        }
    }

    private void BtnAutoDetect_Click(object sender, RoutedEventArgs e)
    {
        _engine.AutoFillPaths(_config, forceRedetectGame: true);
        _engine.SaveConfig(_config);
        RefreshAll(logCheck: true);
    }

    private void BtnBrowseGame_Click(object sender, RoutedEventArgs e)
    {
        using var dlg = new Forms.FolderBrowserDialog
        {
            Description = "เลือกโฟลเดอร์เกม Azur Promilia JP (ที่มี AzurPromiliaJP.exe)",
            SelectedPath = Directory.Exists(_config.GameRoot) ? _config.GameRoot : ""
        };
        if (dlg.ShowDialog() == Forms.DialogResult.OK)
        {
            _config.GameRoot = PatchEngine.NormPath(dlg.SelectedPath);
            _engine.AutoFillPaths(_config);
            _engine.SaveConfig(_config);
            AppendJournal($"ตั้งค่าโฟลเดอร์เกมเป็น: {_config.GameRoot}");
            RefreshAll(logCheck: true);
        }
    }

    private void BtnUseEmbedded_Click(object sender, RoutedEventArgs e)
    {
        _config.ThaiModRoot = PatchEngine.EmbeddedSourceToken;
        _engine.SaveConfig(_config);
        AppendJournal("สลับแหล่งแพตช์กลับมาใช้แพตช์ภาษาไทยที่ฝังในตัวแอป (Built-in)");
        RefreshAll();
    }

    private void BtnBrowseModFolder_Click(object sender, RoutedEventArgs e)
    {
        using var dlg = new Forms.FolderBrowserDialog
        {
            Description = "เลือกโฟลเดอร์ม็อดภาษาไทย (ที่มี AzurPromiliaJP_Data)",
            SelectedPath = Directory.Exists(_config.ThaiModRoot) ? _config.ThaiModRoot : ""
        };
        if (dlg.ShowDialog() == Forms.DialogResult.OK)
        {
            _config.ThaiModRoot = PatchEngine.NormPath(dlg.SelectedPath);
            _engine.SaveConfig(_config);
            AppendJournal($"ตั้งค่าโฟลเดอร์ม็อดภาษาไทยเป็น: {_config.ThaiModRoot}");
            RefreshAll(logCheck: true);
        }
    }

    private async void BtnImportZip_Click(object sender, RoutedEventArgs e)
    {
        if (_isBusy) return;
        using var dlg = new Forms.OpenFileDialog
        {
            Title = "เลือกไฟล์ ZIP ม็อดภาษาไทย Azur Promilia JP",
            Filter = "ZIP Archive (*.zip)|*.zip"
        };
        if (dlg.ShowDialog() != Forms.DialogResult.OK) return;

        SetBusy(true);
        try
        {
            var zipPath = dlg.FileName;
            var extractedRoot = await Task.Run(() =>
                _engine.ExtractThaiZip(zipPath, (p, t) => SetProgress(p, t), AppendJournal));
            _config.ThaiModRoot = extractedRoot;
            _engine.SaveConfig(_config);
            RefreshAll(logCheck: true);
        }
        catch (Exception ex)
        {
            AppendJournal($"ข้อผิดพลาด: {ex.Message}");
            await ShowModalAsync("นำเข้าไฟล์ ZIP ไม่สำเร็จ", ex.Message, kind: "error");
        }
        finally
        {
            SetProgress(0, "", visible: false);
            SetBusy(false);
        }
    }

    private async void BtnApplyThai_Click(object sender, RoutedEventArgs e)
    {
        if (_isBusy) return;
        RefreshAll();

        if (_lastStatus.HasInterruptedPatch)
        {
            if (await ShowModalAsync("พบแพตช์ค้างกลางทาง",
                "พบการติดตั้งที่ค้างกลางทางอยู่ ต้องการกู้คืนไฟล์ต้นฉบับให้เรียบร้อยก่อนหรือไม่?",
                kind: "warning", isConfirm: true, okText: "กู้คืนเลย"))
                BtnRecoverPatch_Click(sender, e);
            return;
        }

        if ((_lastStatus.Code is LangStatusCode.EnglishCpdd or LangStatusCode.Conflict) && _lastStatus.Cpdd.Active)
        {
            var hasCpdd = !string.IsNullOrWhiteSpace(_config.CpddExe) && File.Exists(_config.CpddExe);
            if (await ShowModalAsync("ต้องคืนค่า JP ใน CPDD ก่อน",
                PatchEngine.DescribeCpddBlock(_lastStatus.Cpdd) + (hasCpdd ? "\n\nต้องการเปิด CPDD ตอนนี้เลยหรือไม่?" : ""),
                kind: "warning", isConfirm: hasCpdd, okText: hasCpdd ? "เปิด CPDD" : "ตกลง") && hasCpdd)
                LaunchCpddProcess();
            return;
        }

        if (_lastStatus.BuildWarnings.Count > 0)
        {
            var msg = "พบเวอร์ชันบิลด์เกมไม่ตรงกับม็อดภาษาไทย:\n\n" +
                      string.Join("\n", _lastStatus.BuildWarnings) +
                      "\n\nยังต้องการติดตั้งต่อหรือไม่?";
            if (!await ShowModalAsync("คำเตือนเวอร์ชันเกมไม่ตรง", msg, kind: "warning", isConfirm: true, okText: "ติดตั้งต่อ"))
                return;
        }

        SetBusy(true);
        try
        {
            if (PatchEngine.IsEmbeddedSource(_config.ThaiModRoot))
            {
                // split packs (only the pieces whose SHA-256 changed are downloaded); a single ThaiPatchPayload.bin
                // from older releases only when there are no packs to be had
                bool split = await Task.Run(() => ThaiPacks.SyncAsync((p, t) => SetProgress(p, t), AppendJournal));
                if (!split && !PatchEngine.IsPayloadAvailableLocally)
                    await _updater.DownloadPayloadAsync(PatchEngine.CachedPayloadPath, (p, t) => SetProgress(p, t), AppendJournal);
            }
            await Task.Run(() => _engine.ApplyThai(_config, (p, t) => SetProgress(p, t), AppendJournal));
            RefreshAll();
        }
        catch (Exception ex)
        {
            AppendJournal($"ข้อผิดพลาด: {ex.Message}");
            await ShowModalAsync("ติดตั้งภาษาไทยไม่สำเร็จ", ex.Message, kind: "error");
            RefreshAll();
        }
        finally
        {
            SetProgress(0, "", visible: false);
            SetBusy(false);
        }
    }

    private async void BtnRestoreJp_Click(object sender, RoutedEventArgs e)
    {
        if (_isBusy) return;
        RefreshAll();

        if (_lastStatus.Code == LangStatusCode.EnglishCpdd)
        {
            if (await ShowModalAsync("คืนค่าผ่าน CPDD",
                "ไฟล์ที่ CPDD แก้ต้องคืนด้วย CPDD เอง\nกรุณากด 'Restore Japanese' ภายในโปรแกรม CPDD\n\nต้องการเปิด CPDD ตอนนี้หรือไม่?",
                kind: "info", isConfirm: true, okText: "เปิด CPDD"))
                LaunchCpddProcess();
            return;
        }

        SetBusy(true);
        try
        {
            await Task.Run(() => _engine.RestoreJapanese(_config, (p, t) => SetProgress(p, t), AppendJournal));
            RefreshAll();
        }
        catch (Exception ex)
        {
            AppendJournal($"ข้อผิดพลาด: {ex.Message}");
            await ShowModalAsync("คืนค่าไม่สำเร็จ", ex.Message, kind: "error");
        }
        finally
        {
            SetProgress(0, "", visible: false);
            SetBusy(false);
        }
    }

    private async void BtnThaiNews_Click(object sender, RoutedEventArgs e)
    {
        if (_isBusy) return;
        SetBusy(true);
        try
        {
            bool enable = !_lastStatus.ThaiNewsApplied;
            await Task.Run(() => _engine.SetThaiNewsEnabled(enable, AppendJournal));
            RefreshAll();
        }
        catch (Exception ex)
        {
            AppendJournal($"ข้อผิดพลาด: {ex.Message}");
            await ShowModalAsync("จัดการประกาศข่าวไม่สำเร็จ", ex.Message, kind: "warning");
            RefreshAll();
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async void BtnCleanupLegacy_Click(object sender, RoutedEventArgs e)
    {
        if (_isBusy) return;
        if (!await ShowModalAsync("ล้างค่าที่ค้างจากม็อดเสริมรุ่นก่อน",
            "แพตเชอร์รุ่นก่อนเคยแก้ boot.config / ค่า TAA ใน Registry / ฟอนต์ Font-only\n" +
            "จะคืนเฉพาะค่าที่ม็อดเหล่านั้นเขียนไว้ ค่าอื่นที่เกมหรือคุณเปลี่ยนเองจะไม่ถูกแตะ\n\nดำเนินการต่อหรือไม่?",
            kind: "info", isConfirm: true, okText: "คืนค่า"))
            return;
        SetBusy(true);
        try
        {
            await Task.Run(() => _engine.CleanupLegacyMods(_config, (p, t) => SetProgress(p, t), AppendJournal));
            RefreshAll();
        }
        catch (Exception ex)
        {
            AppendJournal($"ข้อผิดพลาด: {ex.Message}");
            await ShowModalAsync("คืนค่าไม่สำเร็จ", ex.Message, kind: "error");
        }
        finally
        {
            SetProgress(0, "", visible: false);
            SetBusy(false);
        }
    }

    private async void BtnOpenWiki_Click(object sender, RoutedEventArgs e)
    {
        if (_isBusy) return;
        // A story_reader.html next to the app (or the dev tree's cleanroom_th) wins; otherwise the copy
        // carried in the Thai payload is unpacked to %LOCALAPPDATA% and opened.
        var baseDir = AppContext.BaseDirectory;
        string[] candidates =
        {
            Path.Combine(baseDir, "story_reader.html"),
            Path.Combine(baseDir, "cleanroom_th", "story_reader.html"),
            Path.GetFullPath(Path.Combine(baseDir, "..", "cleanroom_th", "story_reader.html")),
        };
        var found = candidates.FirstOrDefault(File.Exists);
        if (found is null)
        {
            SetBusy(true);
            try
            {
                // the Wiki is a pack of its own (ThaiWikiPack.zip), fetched only now; older payloads carried it inside
                var wikiZip = await Task.Run(() => ThaiPacks.EnsureWikiAsync((p, t) => SetProgress(p, t), AppendJournal));
                if (wikiZip is { } wz)
                {
                    SetProgress(95, "กำลังแตกไฟล์ Local Wiki...");
                    found = await Task.Run(() => PatchEngine.ExtractWikiFile(wz.Path, wz.Sha256));
                }
                else
                {
                    if (!PatchEngine.HasLocalPayload)
                        await _updater.DownloadPayloadAsync(PatchEngine.CachedPayloadPath, (p, t) => SetProgress(p, t), AppendJournal);
                    SetProgress(2, "กำลังแตกไฟล์ Local Wiki จากแพ็กเกจ...");
                    found = await Task.Run(PatchEngine.ExtractWikiFromPayload);
                }
                if (found != null)
                {
                    if (!Directory.Exists(Path.Combine(PatchEngine.NormPath(_config.GameRoot), "AzurPromiliaJP_Data")))
                        AppendJournal("ยังไม่ได้เลือกโฟลเดอร์เกม: Wiki จะเปิดได้แต่ยังไม่มีรูป (รูปสร้างจากไฟล์เกมในเครื่อง)");
                    else
                    {
                        // reported straight from the worker (SetProgress dispatches itself): a Progress<T> posts
                        // later, so its last report could land after the bar was hidden and leave it stuck on screen
                        var prog = new SyncProgress<(int done, int total)>(t =>
                            SetProgress(t.total == 0 ? 100 : 5 + (int)(95L * t.done / t.total),
                                $"กำลังสร้างรูปใน Wiki จากไฟล์เกมในเครื่อง {t.done:N0} / {t.total:N0}"));
                        var root = _config.GameRoot;
                        var (ok, skipped, total) = await Task.Run(() => PatchEngine.BuildWikiImages(root, prog, default));
                        if (ok + skipped > 0)
                            AppendJournal($"สร้างรูป Wiki จากเกม: {ok:N0} รูป" + (skipped > 0 ? $", ข้าม {skipped:N0} รูป (ไฟล์เกมไม่ตรงกับรุ่นที่ Wiki ทำไว้)" : ""));
                    }
                }
            }
            catch (Exception ex)
            {
                AppendJournal($"เตรียม Local Wiki ไม่สำเร็จ: {ex.Message}");
                await ShowModalAsync("เปิด Local Wiki ไม่สำเร็จ", ex.Message, kind: "error");
                return;
            }
            finally
            {
                SetBusy(false);
                SetProgress(0, "", visible: false);
                RefreshAll();
            }
            if (found is null)
            {
                await ShowModalAsync("แพ็กเกจนี้ไม่มี Local Wiki",
                    "ยังโหลด ThaiWikiPack.zip ไม่ได้ และแพ็กเกจในเครื่องไม่มี Wiki\nตรวจการเชื่อมต่ออินเทอร์เน็ตแล้วกดเปิด Wiki อีกครั้ง", kind: "warning");
                return;
            }
        }
        try
        {
            Process.Start(new ProcessStartInfo(found) { UseShellExecute = true });
            AppendJournal($"เปิด Local Wiki: {found}");
        }
        catch (Exception ex)
        {
            AppendJournal($"เปิด Local Wiki ไม่สำเร็จ: {ex.Message}");
            await ShowModalAsync("เปิด Local Wiki ไม่สำเร็จ", ex.Message, kind: "error");
        }
    }

    private async void BtnOpenCpdd_Click(object sender, RoutedEventArgs e)
    {
        if (_isBusy) return;
        RefreshAll();

        if (string.IsNullOrWhiteSpace(_config.CpddExe) || !File.Exists(_config.CpddExe))
        {
            await ShowModalAsync("ไม่พบ CPDD", "ไม่พบ AzurPromiliaEnglish.exe กรุณาไปที่แท็บ 'ตำแหน่งไฟล์' แล้วกด 'ตั้งค่า CPDD'", kind: "warning");
            return;
        }

        if (_lastStatus.Code is LangStatusCode.Thai or LangStatusCode.ThaiModified or LangStatusCode.Conflict)
        {
            if (!await ShowModalAsync("คืนค่า JP ก่อนเปิด CPDD",
                "ตอนนี้ติดตั้งภาษาไทยอยู่ โปรแกรมจะคืนค่าเป็นภาษาญี่ปุ่นให้ก่อน แล้วจึงเปิด CPDD\nตั้งม็อดใน CPDD เสร็จแล้ว กลับมากดติดตั้งภาษาไทยได้เลย (ม็อดของ CPDD ใช้คู่กับภาษาไทยได้)\n\nดำเนินการต่อหรือไม่?",
                kind: "info", isConfirm: true, okText: "ดำเนินการต่อ"))
                return;

            SetBusy(true);
            try
            {
                await Task.Run(() => _engine.RestoreJapanese(_config, (p, t) => SetProgress(p, t), AppendJournal));
                RefreshAll();
            }
            catch (Exception ex)
            {
                AppendJournal($"ข้อผิดพลาด: {ex.Message}");
                await ShowModalAsync("คืนค่าไม่สำเร็จ", ex.Message, kind: "error");
                SetProgress(0, "", visible: false);
                SetBusy(false);
                return;
            }
            finally
            {
                SetProgress(0, "", visible: false);
                SetBusy(false);
            }
        }

        LaunchCpddProcess();
    }

    private void LaunchCpddProcess()
    {
        if (string.IsNullOrWhiteSpace(_config.CpddExe) || !File.Exists(_config.CpddExe)) return;
        AppendJournal($"กำลังเปิด CPDD: {_config.CpddExe}");
        Process.Start(new ProcessStartInfo(_config.CpddExe) { UseShellExecute = true });
    }

    private async void BtnLaunchGame_Click(object sender, RoutedEventArgs e)
    {
        var exe = Path.Combine(_config.GameRoot, "AzurPromiliaJP.exe");
        if (!File.Exists(exe))
        {
            await ShowModalAsync("ไม่พบตัวเกม", "ไม่พบ AzurPromiliaJP.exe ในโฟลเดอร์เกม กรุณาเลือกโฟลเดอร์เกมในแท็บ 'ตำแหน่งไฟล์'", kind: "warning");
            return;
        }

        var argList = new List<string>();
        var cfgJson = Path.Combine(_config.GameRoot, "game-launcher-config.json");
        if (File.Exists(cfgJson))
        {
            try
            {
                using var doc = System.Text.Json.JsonDocument.Parse(File.ReadAllText(cfgJson));
                if (doc.RootElement.TryGetProperty("params", out var prms) && prms.ValueKind == System.Text.Json.JsonValueKind.Array)
                {
                    foreach (var p in prms.EnumerateArray())
                    {
                        var s = p.GetString();
                        if (!string.IsNullOrWhiteSpace(s)) argList.Add(s);
                    }
                }
            }
            catch { }
        }
        if (argList.Count == 0) argList.Add("-start=azurpromilia_launcher");

        var args = string.Join(" ", argList);
        AppendJournal($"กำลังเปิดเกมโดยตรง (ไม่ผ่าน Official Launcher): {exe} {args}");
        Process.Start(new ProcessStartInfo(exe)
        {
            Arguments = args,
            WorkingDirectory = _config.GameRoot,
            UseShellExecute = true
        });
    }

    private async void BtnOpenDirect_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(_config.LauncherExe) && File.Exists(_config.LauncherExe))
        {
            AppendJournal($"กำลังเปิด Official Launcher: {_config.LauncherExe}");
            Process.Start(new ProcessStartInfo(_config.LauncherExe)
            {
                WorkingDirectory = Path.GetDirectoryName(_config.LauncherExe)!,
                UseShellExecute = true
            });
        }
        else
        {
            if (await ShowModalAsync("ไม่พบ Official Launcher",
                "ไม่พบ AZUPRO_JP_Gamelauncher.exe\nต้องการเลือกตำแหน่งไฟล์ Launcher ตอนนี้หรือไม่?",
                kind: "warning", isConfirm: true, okText: "เลือกไฟล์"))
                BtnSetLauncher_Click(sender, e);
        }
    }

    private void BtnSetLauncher_Click(object sender, RoutedEventArgs e)
    {
        using var dlg = new Forms.OpenFileDialog
        {
            Title = "เลือกไฟล์ AZUPRO_JP_Gamelauncher.exe",
            Filter = "Executable (*.exe)|*.exe"
        };
        if (dlg.ShowDialog() == Forms.DialogResult.OK)
        {
            _config.LauncherExe = dlg.FileName;
            _engine.SaveConfig(_config);
            AppendJournal($"ตั้งค่า Official Launcher เป็น: {_config.LauncherExe}");
            RefreshAll();
        }
    }

    private void Header_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (e.ButtonState == System.Windows.Input.MouseButtonState.Pressed)
            DragMove();
    }

    private void BtnMinimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
    private void BtnClose_Click(object sender, RoutedEventArgs e) => Close();

    private void SelectTab(int idx)
    {
        PanelPatch.Visibility = idx == 0 ? Visibility.Visible : Visibility.Collapsed;
        PanelPaths.Visibility = idx == 1 ? Visibility.Visible : Visibility.Collapsed;
        PanelLog.Visibility   = idx == 2 ? Visibility.Visible : Visibility.Collapsed;

        var activeBg = BrushFromHex("#343840");
        var activeFg = BrushFromHex("#F6F7F9");
        var idleBg   = System.Windows.Media.Brushes.Transparent;
        var idleFg   = BrushFromHex("#48505E");

        TabBtnPatch.Background = idx == 0 ? activeBg : idleBg;
        TabBtnPatch.Foreground = idx == 0 ? activeFg : idleFg;
        TabBtnPaths.Background = idx == 1 ? activeBg : idleBg;
        TabBtnPaths.Foreground = idx == 1 ? activeFg : idleFg;
        TabBtnLog.Background   = idx == 2 ? activeBg : idleBg;
        TabBtnLog.Foreground   = idx == 2 ? activeFg : idleFg;
    }

    private void TabBtnPatch_Click(object sender, RoutedEventArgs e) => SelectTab(0);
    private void TabBtnPaths_Click(object sender, RoutedEventArgs e) => SelectTab(1);
    private void TabBtnLog_Click(object sender, RoutedEventArgs e) => SelectTab(2);

    private void BtnCopyLog_Click(object sender, RoutedEventArgs e)
    {
        System.Windows.Clipboard.SetText(TxtJournal.Text);
        AppendJournal("คัดลอกบันทึกการทำงานไปยังคลิปบอร์ดแล้ว");
    }

    private void BtnClearLog_Click(object sender, RoutedEventArgs e)
    {
        TxtJournal.Clear();
        AppendJournal("ล้างบันทึกการทำงานแล้ว");
    }

    private void BtnOpenBackups_Click(object sender, RoutedEventArgs e)
    {
        Process.Start(new ProcessStartInfo("explorer.exe", _engine.AppDataDir) { UseShellExecute = true });
    }

    private void BtnSetCpdd_Click(object sender, RoutedEventArgs e)
    {
        using var dlg = new Forms.OpenFileDialog
        {
            Title = "เลือกไฟล์ AzurPromiliaEnglish.exe (CPDD)",
            Filter = "Executable (*.exe)|*.exe"
        };
        if (dlg.ShowDialog() == Forms.DialogResult.OK)
        {
            _config.CpddExe = dlg.FileName;
            _engine.SaveConfig(_config);
            AppendJournal($"ตั้งค่า CPDD เป็น: {_config.CpddExe}");
            RefreshAll();
        }
    }
}

/// <summary>IProgress that runs the handler on the reporting thread, in order, with nothing queued after the work ends.</summary>
internal sealed class SyncProgress<T>(Action<T> handler) : IProgress<T>
{
    public void Report(T value) => handler(value);
}
