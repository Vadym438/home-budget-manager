using Microsoft.Data.Sqlite;

namespace HomeBudgetManager.Tests;

/// <summary>
/// Test dymny szkieletu: sprawdza, że łańcuch odwołań
/// HomeBudgetManager.Tests → HomeBudgetManager.Core → Microsoft.Data.Sqlite działa
/// oraz że natywny silnik SQLite jest dostępny na tej maszynie.
/// </summary>
public class ScaffoldSmokeTests
{
    [Fact]
    public void Sqlite_in_memory_database_opens_and_queries()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "CREATE TABLE smoke (id INTEGER PRIMARY KEY, value TEXT);";
        command.ExecuteNonQuery();

        command.CommandText = "INSERT INTO smoke (value) VALUES ('ok');";
        command.ExecuteNonQuery();

        command.CommandText = "SELECT value FROM smoke;";
        Assert.Equal("ok", command.ExecuteScalar());
    }
}
