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
        base.OnStartup(e);
    }
}
