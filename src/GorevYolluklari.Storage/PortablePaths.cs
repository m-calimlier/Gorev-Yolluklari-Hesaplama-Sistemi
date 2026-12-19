namespace GorevYolluklari.Storage;

public static class PortablePaths
{
    // Açık test/taşıma seçeneği; varsayılan kalıcı veri kökü yalnız masaüstüdür.
    internal static string? TestRoot { get; set; }
    public static string Root => TestRoot ?? ResolveDesktopRoot(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory));
    public static string ResolveDesktopRoot(string desktop)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(desktop);
        return Path.Combine(Path.GetFullPath(desktop), "Görev Yollukları Hesaplama Sistemi");
    }
    public static string Data => Path.Combine(Root, "Veriler");
    public static string Backups => Path.Combine(Root, "Yedekler");
    public static string Outputs => Path.Combine(Root, "Ciktilar");
    public static string Sources => Path.Combine(Root, "Kaynaklar");

    public static void EnsureFolders()
    {
        Directory.CreateDirectory(Data);
        Directory.CreateDirectory(Backups);
        Directory.CreateDirectory(Outputs);
        Directory.CreateDirectory(Sources);
    }
}
