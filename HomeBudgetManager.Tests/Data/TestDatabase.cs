using HomeBudgetManager.Core.Data;
using Microsoft.Data.Sqlite;

namespace HomeBudgetManager.Tests.Data;

/// <summary>
/// Tymczasowa baza danych SQLite zapisywana w pliku. Powstaje na czas jednego testu
/// i jest usuwana wraz z plikami pomocniczymi WAL po jego zakończeniu.
/// Używamy pliku (a nie <c>:memory:</c>), ponieważ każde połączenie
/// w warstwie danych jest krótkotrwałe i musi widzieć ten sam schemat.
/// </summary>
public sealed class TestDatabase : IDisposable
{
    private readonly string _databasePath;

    /// <summary>Tworzy bazę danych z kompletnym schematem.</summary>
    public TestDatabase()
    {
        _databasePath = Path.Combine(Path.GetTempPath(), $"hbm-test-{Guid.NewGuid():N}.db");
        Database = new SqliteDatabase(_databasePath);
        new SchemaManager(Database).Initialize();
    }

    /// <summary>Baza danych gotowa do użycia.</summary>
    public SqliteDatabase Database { get; }

    /// <inheritdoc />
    public void Dispose()
    {
        SqliteConnection.ClearAllPools();

        foreach (var suffix in new[] { string.Empty, "-wal", "-shm" })
        {
            TryDelete(_databasePath + suffix);
        }
    }

    private static void TryDelete(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch (IOException)
        {
            // Pozostawiony plik tymczasowy nie może wywrócić testu.
        }
        catch (UnauthorizedAccessException)
        {
            // j.w.
        }
    }
}
