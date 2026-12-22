using System.IO;
using System.Windows;

namespace AzurPromiliaThaiPatcher;

public partial class App : System.Windows.Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        // Test hooks never fetch layout rules from GitHub: they test the payload's own copy (or one next to the app).
        if (e.Args.Length > 0 && e.Args[0].StartsWith("--", StringComparison.Ordinal))
        {
            PatchEngine.LayoutRulesUrl = null;
            // test hooks never touch the real pack cache or the network channel (AZPTH_TEST_* point them elsewhere)
            ThaiPacks.ChannelUrl = Environment.GetEnvironmentVariable("AZPTH_TEST_CHANNEL");
            ThaiPacks.PacksDirOverride = Environment.GetEnvironmentVariable("AZPTH_TEST_PACKS")
                                         ?? Path.Combine(Path.GetTempPath(), "azpth_test_packs");
        }
        if (e.Args.Length >= 4 && e.Args[0] == "--packs-test")
        {
            // test hook: --packs-test <packs dir> <channel path|url> <report>: SyncAsync against that channel
            var log = new System.Text.StringBuilder();
            try
            {
                ThaiPacks.PacksDirOverride = e.Args[1]; ThaiPacks.ChannelUrl = e.Args[2];
                bool ok = Task.Run(() => ThaiPacks.SyncAsync((_, _) => { }, l => { lock (log) log.AppendLine(l); })).GetAwaiter().GetResult();
                File.WriteAllText(e.Args[3], log + $"split={ok}\nOK"); Shutdown(0);
            }
            catch (Exception ex) { File.WriteAllText(e.Args[3], $"{log}FAILED: {ex}"); Shutdown(1); }
            return;
        }
        if (e.Args.Length >= 5 && e.Args[0] == "--wiki-test")
        {
            // test hook: --wiki-test <packs dir> <channel path|url> <wiki dir> <report>: Open Wiki without the browser
            var log = new System.Text.StringBuilder();
            try
            {
                ThaiPacks.PacksDirOverride = e.Args[1]; ThaiPacks.ChannelUrl = e.Args[2]; PatchEngine.WikiDirOverride = e.Args[3];
                var z = Task.Run(() => ThaiPacks.EnsureWikiAsync((_, _) => { }, l => { lock (log) log.AppendLine(l); })).GetAwaiter().GetResult()
                        ?? throw new InvalidOperationException("no wiki");
                var page = PatchEngine.ExtractWikiFile(z.Path, z.Sha256);
                File.WriteAllText(e.Args[4], log + $"zip={z.Path}\npage={page}\nOK"); Shutdown(0);
            }
            catch (Exception ex) { File.WriteAllText(e.Args[4], $"{log}FAILED: {ex}"); Shutdown(1); }
            return;
        }
        if (e.Args.Length >= 3 && e.Args[0] == "--self-test")
        {
            try
            {
                var report = PatchEngine.VerifyEmbeddedPayloadInMemory(e.Args[1]);
                File.WriteAllText(e.Args[2], report);
                Shutdown(0);
            }
            catch (Exception ex)
            {
                File.WriteAllText(e.Args[2], $"FAILED: {ex}");
                Shutdown(1);
            }
            return;
        }
        if (e.Args.Length >= 5 && e.Args[0] == "--install-test")
        {
            // test hook: --install-test <game dir> <scratch root for state/backups/hotfix> <install|restore> <report>
            var log = new System.Text.StringBuilder();
            try
            {
                PatchEngine.HotfixDirOverride = Path.Combine(e.Args[2], "hotfix");
                ThaiPacks.PacksDirOverride = Path.Combine(e.Args[2], "packs");
                var eng = new PatchEngine(e.Args[2]);
                var cfg = new AppConfig { GameRoot = e.Args[1], ThaiModRoot = PatchEngine.EmbeddedSourceToken };
                if (e.Args[3] == "restore") eng.RestoreJapanese(cfg, (_, _) => { }, l => log.AppendLine(l));
                else eng.ApplyThai(cfg, (_, _) => { }, l => log.AppendLine(l));
                File.WriteAllText(e.Args[4], log + "OK"); Shutdown(0);
            }
            catch (Exception ex) { File.WriteAllText(e.Args[4], $"{log}FAILED: {ex}"); Shutdown(1); }
            return;
        }
        if (e.Args.Length >= 4 && e.Args[0] == "--dynamic-test")
        {
            // test hook: --dynamic-test <game dir> <out dir> <report>
            try { File.WriteAllText(e.Args[3], new PatchEngine().DynamicInstallForTest(e.Args[1], e.Args[2])); Shutdown(0); }
            catch (Exception ex) { File.WriteAllText(e.Args[3], $"FAILED: {ex}"); Shutdown(1); }
            return;
        }
        if (e.Args.Length >= 6 && e.Args[0] == "--layout-test")
        {
            // test hook: --layout-test <game dir> <default manifest> <string pool> <layout_rules.json> <report>
            //            [out dir|-] [key blobs dir|-] [current manifest|-] [items.json|-]
            string? Opt(int i) => e.Args.Length > i && e.Args[i] != "-" ? e.Args[i] : null;
            try
            {
                File.WriteAllText(e.Args[5], PatchEngine.LayoutForTest(e.Args[1], e.Args[2], e.Args[3], e.Args[4], Opt(6), Opt(7), Opt(8), Opt(9)));
                Shutdown(0);
            }
            catch (Exception ex) { File.WriteAllText(e.Args[5], $"FAILED: {ex}"); Shutdown(1); }
            return;
        }
        if (e.Args.Length >= 4 && e.Args[0] == "--merge-test")
        {
            // test hook: --merge-test <game dir> <out dir> <report>
            try { File.WriteAllText(e.Args[3], new PatchEngine().DefaultPackageMergeForTest(e.Args[1], e.Args[2])); Shutdown(0); }
            catch (Exception ex) { File.WriteAllText(e.Args[3], $"FAILED: {ex}"); Shutdown(1); }
            return;
        }
        if (e.Args.Length >= 3 && e.Args[0] == "--camera-test")
        {
            // test hook: --camera-test <h3y out> <report>
            try { File.WriteAllText(e.Args[2], new PatchEngine().CameraModsForTest(e.Args[1])); Shutdown(0); }
            catch (Exception ex) { File.WriteAllText(e.Args[2], $"FAILED: {ex}"); Shutdown(1); }
            return;
        }
        if (e.Args.Length >= 5 && e.Args[0] == "--manifest-test")
        {
            // test hook: --manifest-test <cpdd pool> <jp raw_base manifest> <manifest out> <report>
            try { File.WriteAllText(e.Args[4], PatchEngine.CpddManifestForTest(e.Args[1], e.Args[2], e.Args[3])); Shutdown(0); }
            catch (Exception ex) { File.WriteAllText(e.Args[4], $"FAILED: {ex}"); Shutdown(1); }
            return;
        }
        if (e.Args.Length >= 4 && e.Args[0] == "--vstring-test")
        {
            // test hook: --vstring-test <pool in> <pool out> <report>
            try { File.WriteAllText(e.Args[3], PatchEngine.RemapPoolForTest(e.Args[1], e.Args[2])); Shutdown(0); }
            catch (Exception ex) { File.WriteAllText(e.Args[3], $"FAILED: {ex}"); Shutdown(1); }
            return;
        }
        if (e.Args.Length >= 5 && e.Args[0] == "--wiki-images")
        {
            // test hook: --wiki-images <AzurPromiliaJP_Data> <out dir> <wiki_imgmap.json> <report>
            try
            {
                List<WikiImageExtractor.Entry> map;
                using (var fs = File.OpenRead(e.Args[3])) map = WikiImageExtractor.LoadMap(fs);
                var sw = System.Diagnostics.Stopwatch.StartNew();
                var (ok, skipped) = WikiImageExtractor.Run(e.Args[1], e.Args[2], map, null, default);
                File.WriteAllText(e.Args[4], $"ok={ok} skipped={skipped} total={map.Count} ms={sw.ElapsedMilliseconds}");
                Shutdown(0);
            }
            catch (Exception ex)
            {
                File.WriteAllText(e.Args[4], $"FAILED: {ex}");
                Shutdown(1);
            }
            return;
        }
        if (e.Args.Length >= 5 && e.Args[0] == "--wiki-scenes")
        {
            // test hook: --wiki-scenes <AzurPromiliaJP_Data> <out dir> <wiki_scenes.json> <report> [key filter]
            try
            {
                List<WikiSceneRenderer.Scene> scenes;
                using (var fs = File.OpenRead(e.Args[3])) scenes = WikiSceneRenderer.LoadScenes(fs);
                if (e.Args.Length >= 6) scenes = scenes.FindAll(s => s.o.Contains(e.Args[5]));
                var log = new List<string>();
                var sw = System.Diagnostics.Stopwatch.StartNew();
                var (ok, skipped) = WikiSceneRenderer.Run(e.Args[1], e.Args[2], scenes, null, default, log);
                File.WriteAllText(e.Args[4], $"ok={ok} skipped={skipped} total={scenes.Count} ms={sw.ElapsedMilliseconds}\n{string.Join("\n", log)}");
                Shutdown(0);
            }
            catch (Exception ex)
            {
                File.WriteAllText(e.Args[4], $"FAILED: {ex}");
                Shutdown(1);
            }
            return;
        }
        base.OnStartup(e);
    }
}
