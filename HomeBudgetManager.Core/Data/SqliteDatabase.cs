using Microsoft.Data.Sqlite;

namespace HomeBudgetManager.Core.Data;

/// <summary>
/// Warstwa dostępu do bazy danych SQLite — zarządza połączeniami i ustawieniami sesji.
/// Każde połączenie jest krótkotrwałe i zamykane po zakończeniu operacji.
/// </summary>
public sealed class SqliteDatabase : IDisposable
{
    private readonly string _connectionString;

    /// <summary>Tworzy obiekt bazy dla podanej ścieżki pliku.</summary>
    public SqliteDatabase(string databasePath)
    {
        if (string.IsNullOrWhiteSpace(databasePath))
        {
            throw new ArgumentException("Ścieżka bazy danych nie może być pusta.", nameof(databasePath));
        }

        DatabasePath = databasePath;
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath,
            Mode = SqliteOpenMode.ReadWriteCreate
        }.ToString();
    }

    /// <summary>Ścieżka pliku bazy danych.</summary>
    public string DatabasePath { get; }

    /// <summary>
    /// Otwiera połączenie z bazą i stosuje ustawienia sesji (WAL, klucze obce, czas oczekiwania).
    /// </summary>
    public SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        ApplyPragmas(connection);
        return connection;
    }

    /// <summary>
    /// Zwraca identyfikator ostatnio wstawionego wiersza.
    /// Funkcja <c>last_insert_rowid()</c> jest zasięgnięta do połączenia,
    /// dlatego należy wywołać ją na tym samym połączeniu, w którym wykonano <c>INSERT</c>.
    /// </summary>
    public long GetLastInsertRowId(SqliteConnection connection)
    {
        ArgumentNullException.ThrowIfNull(connection);
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT last_insert_rowid();";
        return Convert.ToInt64(command.ExecuteScalar(), System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>Stosuje parametry sesji wymagane przez aplikację.</summary>
    private static void ApplyPragmas(SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = """
            PRAGMA journal_mode = WAL;
            PRAGMA foreign_keys = ON;
            PRAGMA busy_timeout = 5000;
            """;
        command.ExecuteNonQuery();
    }

    /// <inheritdoc />
    public void Dispose()
    {
        // Połączenia są zamykane natychmiast po użyciu — nie ma zasobów do zwolnienia.
        GC.SuppressFinalize(this);
    }
}
