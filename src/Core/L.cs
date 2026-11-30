namespace MemcardManager.Core;

/// <summary>Where settings and backups live: next to the EXE (portable) or, if that folder is read-only, in %LOCALAPPDATA%.</summary>
public static class AppPaths
{
    static string? _dataDir;

    public static string DataDir => _dataDir ??= Resolve();

    static string Resolve()
    {
        string exeDir = AppContext.BaseDirectory;
        try
        {
            string probe = Path.Combine(exeDir, $".write_test_{Environment.ProcessId}.tmp");
            File.WriteAllBytes(probe, Array.Empty<byte>());
            File.Delete(probe);
            return exeDir;
        }
        catch
        {
            string d = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PSMemoMan");
            Directory.CreateDirectory(d);
            return d;
        }
    }
}

/// <summary>
/// Minimal UI localisation: every user visible text is written as L.T("Deutsch", "English").
/// The language is chosen once at start-up (setting or system language).
/// </summary>
public static class L
{
    /// <summary>true = English, false = German.</summary>
    public static bool En { get; set; }

    public static string T(string de, string en) => En ? en : de;

    /// <summary>"de" / "en" / "" (= system language).</summary>
    public static void Init(string? setting)
    {
        En = setting switch
        {
            "de" => false,
            "en" => true,
            _ => System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName != "de"
        };
    }
}
