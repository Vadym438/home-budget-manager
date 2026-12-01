using Microsoft.Data.Sqlite;

namespace HomeBudgetManager.Core.Data;

/// <summary>
/// Warstwa dostępu do bazy danych SQLite — zarządza połączeniami, schematem
/// i ustawieniami sesji. Każde połączenie jest krótkotrwałe i zamykane
/// natychmiast po zakończeniu operacji.
/// </summary>
public sealed class Database
{
    /// <summary>Aktualna wersja schematu zapisywana w <c>PRAGMA user_version</c>.</summary>
    public const int CurrentSchemaVersion = 2;

    private readonly string _connectionString;

    /// <summary>Tworzy obiekt bazy dla podanej ścieżki pliku.</summary>
    public Database(string databasePath)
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

    /// <summary>Domyślna ścieżka pliku bazy danych aplikacji.</summary>
    public static string DefaultPath => Path.Combine(AppContext.BaseDirectory, "data", "budget.db");

    /// <summary>
    /// Otwiera połączenie z bazą i stosuje ustawienia sesji (WAL, klucze obce, czas oczekiwania).
    /// </summary>
    public SqliteConnection Open()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            PRAGMA journal_mode = WAL;
            PRAGMA foreign_keys = ON;
            PRAGMA busy_timeout = 5000;
            """;
        command.ExecuteNonQuery();

        return connection;
    }

    /// <summary>
    /// Tworzy tabele (jeśli nie istnieją), ustawia wersję schematu i uzupełnia bazę
    /// podstawowymi kategoriami. Gdy baza pochodzi ze starszej wersji schematu,
    /// najpierw powstaje jej kopia zapasowa, a dopiero potem nowy układ tabel.
    /// </summary>
    public void Initialize()
    {
        var directory = Path.GetDirectoryName(DatabasePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var existedBefore = File.Exists(DatabasePath);

        using var connection = Open();
        var version = ReadSchemaVersion(connection);

        if (existedBefore && version != CurrentSchemaVersion)
        {
            CreateBackup(connection);
            DropLegacyTables(connection);
        }

        using var command = connection.CreateCommand();
        command.CommandText = SchemaSql;
        command.ExecuteNonQuery();

        command.CommandText = $"PRAGMA user_version = {CurrentSchemaVersion};";
        command.ExecuteNonQuery();

        SeedCategories(connection);
    }

    /// <summary>Odczytuje wersję schematu zapisaną w <c>PRAGMA user_version</c>.</summary>
    private static int ReadSchemaVersion(SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA user_version;";
        return Convert.ToInt32(command.ExecuteScalar(), System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Tworzy kopię zapasową bazy danych przed zmianą schematu.
    /// Kopia jest spójna dzięki poleceniu <c>VACUUM INTO</c>.
    /// </summary>
    private void CreateBackup(SqliteConnection connection)
    {
        var backupPath = DatabasePath + ".bak";

        try
        {
            if (File.Exists(backupPath))
            {
                File.Delete(backupPath);
            }

            using var command = connection.CreateCommand();
            command.CommandText = $"VACUUM INTO '{backupPath.Replace("'", "''")}';";
            command.ExecuteNonQuery();
        }
        catch (SqliteException)
        {
            // Brak kopii nie może zablokować uruchomienia aplikacji.
        }
        catch (IOException)
        {
            // j.w.
        }
    }

    /// <summary>Usuwa tabele starszej wersji schematu — ich dane zastąpi nowy układ.</summary>
    private static void DropLegacyTables(SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = """
            DROP TABLE IF EXISTS savings_contributions;
            DROP TABLE IF EXISTS savings_goals;
            DROP TABLE IF EXISTS transactions;
            DROP TABLE IF EXISTS budget_plan_items;
            DROP TABLE IF EXISTS budget_plans;
            DROP TABLE IF EXISTS recurring_payments;
            DROP TABLE IF EXISTS budget_plan;
            DROP TABLE IF EXISTS wallets;
            DROP TABLE IF EXISTS categories;
            """;
        command.ExecuteNonQuery();
    }

    /// <summary>Definicja sześciu tabel bazy danych.</summary>
    private const string SchemaSql = """
        CREATE TABLE IF NOT EXISTS categories (
          id INTEGER PRIMARY KEY AUTOINCREMENT,
          name TEXT NOT NULL UNIQUE,
          kind TEXT NOT NULL CHECK (kind IN ('income','expense')));

        CREATE TABLE IF NOT EXISTS wallets (
          id INTEGER PRIMARY KEY AUTOINCREMENT,
          name TEXT NOT NULL UNIQUE,
          kind TEXT NOT NULL DEFAULT 'Cash',
          balance REAL NOT NULL DEFAULT 0);

        CREATE TABLE IF NOT EXISTS transactions (
          id INTEGER PRIMARY KEY AUTOINCREMENT,
          kind TEXT NOT NULL CHECK (kind IN ('income','expense')),
          amount REAL NOT NULL CHECK (amount > 0),
          category_id INTEGER NOT NULL REFERENCES categories(id),
          wallet_id INTEGER REFERENCES wallets(id),
          occurred_on TEXT NOT NULL,
          description TEXT NOT NULL DEFAULT '');

        CREATE INDEX IF NOT EXISTS ix_transactions_date ON transactions(occurred_on);

        CREATE TABLE IF NOT EXISTS savings_goals (
          id INTEGER PRIMARY KEY AUTOINCREMENT,
          name TEXT NOT NULL,
          target_amount REAL NOT NULL CHECK (target_amount > 0),
          current_amount REAL NOT NULL DEFAULT 0,
          deadline TEXT,
          is_completed INTEGER NOT NULL DEFAULT 0);

        CREATE TABLE IF NOT EXISTS savings_contributions (
          id INTEGER PRIMARY KEY AUTOINCREMENT,
          goal_id INTEGER NOT NULL REFERENCES savings_goals(id) ON DELETE CASCADE,
          amount REAL NOT NULL CHECK (amount > 0),
          contributed_on TEXT NOT NULL,
          note TEXT NOT NULL DEFAULT '');

        CREATE TABLE IF NOT EXISTS budget_plan (
          month TEXT NOT NULL,
          category_id INTEGER NOT NULL REFERENCES categories(id),
          planned_amount REAL NOT NULL CHECK (planned_amount >= 0),
          PRIMARY KEY (month, category_id));
        """;

    /// <summary>Dodaje podstawowe kategorie, jeśli ich jeszcze nie ma.</summary>
    private static void SeedCategories(SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT OR IGNORE INTO categories (name, kind) VALUES
              ('Mieszkanie', 'expense'),
              ('Jedzenie', 'expense'),
              ('Transport', 'expense'),
              ('Zdrowie', 'expense'),
              ('Rozrywka', 'expense'),
              ('Odzież', 'expense'),
              ('Wynagrodzenie', 'income'),
              ('Premia', 'income'),
              ('Zlecenie', 'income'),
              ('Prezent', 'income');
            """;
        command.ExecuteNonQuery();
    }
}
