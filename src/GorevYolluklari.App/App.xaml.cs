using System.Windows;
using GorevYolluklari.Storage;

namespace GorevYolluklari.App;

public partial class App : System.Windows.Application
{
    private static void InstallDefaultTariff()
    {
        var path = System.IO.Path.Combine(PortablePaths.Sources, "02_Butce_ve_Tarifeler", "2026_H_Cetveli_Dogrulanmis_OnHesap.json");
        if (System.IO.File.Exists(path)) return;
        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path)!);
        using var resource = typeof(App).Assembly.GetManifestResourceStream("DefaultTariff2026.json")
            ?? throw new System.IO.IOException("Paketin tarife kaynağı bulunamadı.");
        var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var file = System.IO.File.Create(temporary)) resource.CopyTo(file);
            try { System.IO.File.Move(temporary, path); }
            catch (System.IO.IOException) when (System.IO.File.Exists(path)) { }
        }
        finally { System.IO.File.Delete(temporary); }
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        try
        {
            if (e.Args.Contains("--ornek", StringComparer.Ordinal))
                PortablePaths.TestRoot = DemoWorkspace.Create();
            PortablePaths.EnsureFolders();
            InstallDefaultTariff();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Veri klasörleri oluşturulamadı: " + ex.Message + "\nMasaüstündeki Görev Yollukları Hesaplama Sistemi klasörünün yazma izinlerini kontrol edin.", "Dosya erişim hatası", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
            return;
        }
        base.OnStartup(e);
    }
}
