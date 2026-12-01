using HomeBudgetManager.Core.Data;
using Microsoft.Data.Sqlite;

namespace HomeBudgetManager.Tests.Data;

/// <summary>
/// Testy tworzenia kopii zapasowej bazy danych przed zmianą schematu.
/// </summary>
public class SchemaBackupTests
{
    [Fact]
    public void Pierwsze_uruchomienie_nie_tworzy_kopii_zapasowej()
    {
        using var database = new TestDatabase();
        var path = database.Database.DatabasePath;

        Assert.False(File.Exists(path + ".bak"));
    }

    [Fact]
    public void Przed_zmiana_wersji_schematu_powstaje_kopia_zapasowa()
    {
        using var database = new TestDatabase();
        var path = database.Database.DatabasePath;

        SetSchemaVersion(database, 0);

        new SchemaManager(database.Database).Initialize();

        Assert.True(File.Exists(path + ".bak"));
    }

    [Fact]
    public void Kopia_zapasowa_zawiera_dane_przed_zmiana()
    {
        using var database = new TestDatabase();
        var path = database.Database.DatabasePath;

        Execute(database, "INSERT INTO categories (name, type) VALUES ('Kopia', 'expense');");
        SetSchemaVersion(database, 0);

        new SchemaManager(database.Database).Initialize();

        using var backup = new SqliteConnection($"Data Source={path}.bak");
        backup.Open();
        using var reader = backup.CreateCommand();
        reader.CommandText = "SELECT COUNT(*) FROM categories WHERE name = 'Kopia';";
        Assert.Equal(1L, Convert.ToInt64(reader.ExecuteScalar()));
    }

    [Fact]
    public void Po_nadaniu_aktualnej_wersji_kopia_nie_jest_tworzona()
    {
        using var database = new TestDatabase();
        var path = database.Database.DatabasePath;

        new SchemaManager(database.Database).Initialize();

        Assert.False(File.Exists(path + ".bak"));
    }

    /// <summary>Ustawia wersję schematu w bazie danych.</summary>
    private static void SetSchemaVersion(TestDatabase database, int version)
        => Execute(database, $"PRAGMA user_version = {version};");

    /// <summary>Wykonuje pojedyncze polecenie SQL.</summary>
    private static void Execute(TestDatabase database, string sql)
    {
        using var connection = database.Database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}
