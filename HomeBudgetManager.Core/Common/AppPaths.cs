namespace HomeBudgetManager.Core.Common;

/// <summary>
/// Ścieżki plików używanych przez aplikację. Baza danych i logi trzymane są obok
/// pliku wykonywalnego, w katalogach wyłączonych z kontroli wersji.
/// </summary>
public static class AppPaths
{
    /// <summary>Katalog bazowy aplikacji.</summary>
    public static string BaseDirectory { get; } = AppContext.BaseDirectory;

    /// <summary>Katalog z lokalną bazą danych.</summary>
    public static string DataDirectory => Path.Combine(BaseDirectory, "data");

    /// <summary>Ścieżka pliku bazy danych SQLite.</summary>
    public static string DatabasePath => Path.Combine(DataDirectory, "budget.db");

    /// <summary>Katalog z logami aplikacji.</summary>
    public static string LogDirectory => Path.Combine(BaseDirectory, "logs");

    /// <summary>Ścieżka pliku logu.</summary>
    public static string LogPath => Path.Combine(LogDirectory, "app.log");

    /// <summary>Tworzy katalogi na bazę danych i logi, jeśli jeszcze nie istnieją.</summary>
    public static void EnsureDirectories()
    {
        Directory.CreateDirectory(DataDirectory);
        Directory.CreateDirectory(LogDirectory);
    }
}
