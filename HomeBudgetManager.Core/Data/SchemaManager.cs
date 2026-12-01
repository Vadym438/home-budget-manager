using HomeBudgetManager.Core.Common;
using Microsoft.Data.Sqlite;

namespace HomeBudgetManager.Core.Data;

/// <summary>
/// Tworzy i aktualizuje schemat bazy danych. Operacje są idempotentne —
/// można je wywoływać przy każdym uruchomieniu aplikacji.
/// </summary>
public sealed class SchemaManager
{
    /// <summary>Aktualna wersja schematu zapisywana w <c>PRAGMA user_version</c>.</summary>
    public const int CurrentSchemaVersion = 1;

    private readonly SqliteDatabase _database;

    /// <summary>Tworzy menedżera schematu dla podanej bazy.</summary>
    public SchemaManager(SqliteDatabase database)
    {
        ArgumentNullException.ThrowIfNull(database);
        _database = database;
    }

    /// <summary>
    /// Tworzy tabele (jeśli nie istnieją), ustawia wersję schematu
    /// i uzupełnia bazę podstawowymi kategoriami.
    /// Przed zmianą wersji schematu tworzona jest kopia zapasowa bazy.
    /// </summary>
    public void Initialize()
    {
        // Czy plik bazy istniał przed otwarciem połączenia — przy pierwszym
        // uruchomieniu nie ma czego kopiować.
        var existedBefore = File.Exists(_database.DatabasePath);

        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();

        if (existedBefore && ReadSchemaVersion(connection) < CurrentSchemaVersion)
        {
            CreateBackup(connection);
        }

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
    /// Kopia jest spójna dzięki poleceniu <c>VACUUM INTO</c>,
    /// które przenosi dane do nowego pliku wraz z oczyszczoną bazą.
    /// </summary>
    private void CreateBackup(SqliteConnection connection)
    {
        var backupPath = _database.DatabasePath + ".bak";
        if (!File.Exists(_database.DatabasePath))
        {
            return;
        }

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
        catch (SqliteException exception)
        {
            LogWriter.Error("Utworzenie kopii zapasowej bazy danych nie powiodło się.", exception);
        }
        catch (IOException exception)
        {
            LogWriter.Error("Zapis kopii zapasowej bazy danych nie powiódł się.", exception);
        }
    }

    /// <summary>Definicja tabel bazy danych.</summary>
    private const string SchemaSql = """
        CREATE TABLE IF NOT EXISTS categories (
          id INTEGER PRIMARY KEY AUTOINCREMENT,
          name TEXT NOT NULL UNIQUE,
          type TEXT NOT NULL CHECK (type IN ('income','expense')),
          parent_id INTEGER REFERENCES categories(id),
          color TEXT,
          is_archived INTEGER NOT NULL DEFAULT 0);

        CREATE TABLE IF NOT EXISTS wallets (
          id INTEGER PRIMARY KEY AUTOINCREMENT,
          name TEXT NOT NULL UNIQUE,
          balance REAL NOT NULL DEFAULT 0,
          type TEXT NOT NULL DEFAULT 'Cash');

        CREATE TABLE IF NOT EXISTS transactions (
          id INTEGER PRIMARY KEY AUTOINCREMENT,
          type TEXT NOT NULL CHECK (type IN ('income','expense')),
          amount REAL NOT NULL CHECK (amount > 0),
          category_id INTEGER NOT NULL REFERENCES categories(id),
          wallet_id INTEGER REFERENCES wallets(id),
          occurred_on TEXT NOT NULL,
          description TEXT,
          note TEXT,
          created_at TEXT NOT NULL DEFAULT (datetime('now')));

        CREATE INDEX IF NOT EXISTS ix_tx_date ON transactions(occurred_on);
        CREATE INDEX IF NOT EXISTS ix_tx_cat ON transactions(category_id);

        CREATE TABLE IF NOT EXISTS savings_goals (
          id INTEGER PRIMARY KEY AUTOINCREMENT,
          name TEXT NOT NULL,
          target_amount REAL NOT NULL CHECK (target_amount > 0),
          current_amount REAL NOT NULL DEFAULT 0,
          deadline TEXT,
          wallet_id INTEGER REFERENCES wallets(id),
          is_completed INTEGER NOT NULL DEFAULT 0);

        CREATE TABLE IF NOT EXISTS savings_contributions (
          id INTEGER PRIMARY KEY AUTOINCREMENT,
          goal_id INTEGER NOT NULL REFERENCES savings_goals(id) ON DELETE CASCADE,
          amount REAL NOT NULL CHECK (amount > 0),
          contributed_on TEXT NOT NULL,
          note TEXT);

        CREATE TABLE IF NOT EXISTS budget_plans (
          id INTEGER PRIMARY KEY AUTOINCREMENT,
          month TEXT NOT NULL UNIQUE,
          total_planned REAL NOT NULL DEFAULT 0,
          created_at TEXT NOT NULL DEFAULT (datetime('now')));

        CREATE TABLE IF NOT EXISTS budget_plan_items (
          id INTEGER PRIMARY KEY AUTOINCREMENT,
          plan_id INTEGER NOT NULL REFERENCES budget_plans(id) ON DELETE CASCADE,
          category_id INTEGER NOT NULL REFERENCES categories(id),
          planned_amount REAL NOT NULL CHECK (planned_amount >= 0),
          UNIQUE (plan_id, category_id));

        CREATE TABLE IF NOT EXISTS recurring_payments (
          id INTEGER PRIMARY KEY AUTOINCREMENT,
          name TEXT NOT NULL,
          amount REAL NOT NULL CHECK (amount > 0),
          category_id INTEGER NOT NULL REFERENCES categories(id),
          wallet_id INTEGER REFERENCES wallets(id),
          day_of_month INTEGER NOT NULL CHECK (day_of_month BETWEEN 1 AND 31),
          start_date TEXT NOT NULL,
          is_active INTEGER NOT NULL DEFAULT 1,
          description TEXT);
        """;

    /// <summary>Dodaje podstawowe kategorie, jeśli ich jeszcze nie ma.</summary>
    private static void SeedCategories(SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT OR IGNORE INTO categories (name, type, color) VALUES
              ('Mieszkanie', 'expense', '#1F6FEB'),
              ('Jedzenie', 'expense', '#2DA44E'),
              ('Transport', 'expense', '#BF8700'),
              ('Zdrowie', 'expense', '#CF222E'),
              ('Rozrywka', 'expense', '#8250DF'),
              ('Odzież', 'expense', '#DB6D28'),
              ('Wynagrodzenie', 'income', '#0969DA'),
              ('Premia', 'income', '#1A7F37'),
              ('Zlecenie', 'income', '#4AC26B'),
              ('Prezent', 'income', '#E36209');
            """;
        command.ExecuteNonQuery();
    }
}
