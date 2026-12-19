using System.IO;
using System.Windows;

namespace AzurPromiliaThaiPatcher;

public partial class App : System.Windows.Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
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
