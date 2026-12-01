using System.Globalization;
using HomeBudgetManager.Core.Models;
using Microsoft.Data.Sqlite;

namespace HomeBudgetManager.Core.Data;

/// <summary>
/// Dostęp do danych — całe SQL dla modelu znajduje się w tej jednej klasie.
/// Klasa dba też o spójność danych: zmiana salda portfela następuje
/// w tej samej transakcji bazy co zapis operacji finansowej.
/// </summary>
public sealed class Repository
{
    private readonly Database _database;

    /// <summary>Tworzy repozytorium dla podanej bazy danych.</summary>
    public Repository(Database database)
    {
        ArgumentNullException.ThrowIfNull(database);
        _database = database;
    }

    #region Kategorie

    /// <summary>Odczytuje wszystkie kategorie.</summary>
    public IReadOnlyList<Category> GetCategories()
    {
        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT id, name, kind FROM categories ORDER BY kind, name;";

        var items = new List<Category>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new Category
            {
                Id = ReadInt(reader, "id"),
                Name = ReadText(reader, "name"),
                Kind = ReadCategoryKind(reader)
            });
        }

        return items;
    }

    /// <summary>Dodaje kategorię.</summary>
    public Category AddCategory(string name, CategoryKind kind)
    {
        var category = new Category(name, kind);

        try
        {
            using var connection = _database.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "INSERT INTO categories (name, kind) VALUES (@name, @kind);";
            command.Parameters.AddWithValue("@name", category.Name);
            command.Parameters.AddWithValue("@kind", WriteCategoryKind(kind));
            command.ExecuteNonQuery();

            category.Id = (int)ReadLastInsertRowId(connection);
            return category;
        }
        catch (SqliteException exception)
        {
            throw DataError("Dodanie kategorii", exception);
        }
    }

    /// <summary>Aktualizuje kategorię.</summary>
    public void UpdateCategory(Category category)
    {
        ArgumentNullException.ThrowIfNull(category);

        try
        {
            using var connection = _database.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                UPDATE categories
                   SET name = @name,
                       kind = @kind
                 WHERE id = @id;
                """;
            command.Parameters.AddWithValue("@name", category.Name);
            command.Parameters.AddWithValue("@kind", WriteCategoryKind(category.Kind));
            command.Parameters.AddWithValue("@id", category.Id);
            command.ExecuteNonQuery();
        }
        catch (SqliteException exception)
        {
            throw DataError("Aktualizacja kategorii", exception);
        }
    }

    /// <summary>Usuwa kategorię wraz z powiązanymi pozycjami planu budżetu.</summary>
    public void DeleteCategory(int id)
    {
        try
        {
            using var connection = _database.Open();
            using var dbTransaction = connection.BeginTransaction();

            using (var command = CreateCommand(connection, dbTransaction, "DELETE FROM budget_plan WHERE category_id = @id;"))
            {
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
            }

            using (var command = CreateCommand(connection, dbTransaction, "DELETE FROM categories WHERE id = @id;"))
            {
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
            }

            dbTransaction.Commit();
        }
        catch (SqliteException exception)
        {
            throw DataError("Usunięcie kategorii", exception);
        }
    }

    #endregion

    #region Portfele

    /// <summary>Odczytuje wszystkie portfele.</summary>
    public IReadOnlyList<Wallet> GetWallets()
    {
        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT id, name, kind, balance FROM wallets ORDER BY name;";

        var items = new List<Wallet>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(ReadWallet(reader));
        }

        return items;
    }

    /// <summary>Dodaje portfel.</summary>
    public Wallet AddWallet(string name, WalletType type, Money balance)
    {
        var wallet = new Wallet(name, type) { Balance = balance };

        try
        {
            using var connection = _database.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "INSERT INTO wallets (name, kind, balance) VALUES (@name, @kind, @balance);";
            command.Parameters.AddWithValue("@name", wallet.Name);
            command.Parameters.AddWithValue("@kind", wallet.Type.ToString());
            command.Parameters.AddWithValue("@balance", (double)wallet.Balance.Value);
            command.ExecuteNonQuery();

            wallet.Id = (int)ReadLastInsertRowId(connection);
            return wallet;
        }
        catch (SqliteException exception)
        {
            throw DataError("Dodanie portfela", exception);
        }
    }

    /// <summary>Aktualizuje portfel.</summary>
    public void UpdateWallet(Wallet wallet)
    {
        ArgumentNullException.ThrowIfNull(wallet);

        try
        {
            using var connection = _database.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                UPDATE wallets
                   SET name = @name,
                       kind = @kind,
                       balance = @balance
                 WHERE id = @id;
                """;
            command.Parameters.AddWithValue("@name", wallet.Name);
            command.Parameters.AddWithValue("@kind", wallet.Type.ToString());
            command.Parameters.AddWithValue("@balance", (double)wallet.Balance.Value);
            command.Parameters.AddWithValue("@id", wallet.Id);
            command.ExecuteNonQuery();
        }
        catch (SqliteException exception)
        {
            throw DataError("Aktualizacja portfela", exception);
        }
    }

    /// <summary>Usuwa portfel.</summary>
    public void DeleteWallet(int id)
    {
        try
        {
            using var connection = _database.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM wallets WHERE id = @id;";
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
        }
        catch (SqliteException exception)
        {
            throw DataError("Usunięcie portfela", exception);
        }
    }

    #endregion

    #region Operacje

    /// <summary>Odczytuje operacje z wybranego przedziału czasowego.</summary>
    public IReadOnlyList<Transaction> GetTransactions(Period period)
    {
        ArgumentNullException.ThrowIfNull(period);

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT id, kind, amount, category_id, wallet_id, occurred_on, description
              FROM transactions
             WHERE occurred_on BETWEEN @from AND @to
             ORDER BY occurred_on DESC, id DESC;
            """;
        command.Parameters.AddWithValue("@from", period.From.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("@to", period.To.ToString("yyyy-MM-dd"));

        var items = new List<Transaction>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(ReadTransaction(reader));
        }

        return items;
    }

    /// <summary>
    /// Dodaje operację i koryguje saldo wskazanego portfela w tej samej transakcji bazy.
    /// </summary>
    public Transaction AddTransaction(Transaction transaction)
    {
        ArgumentNullException.ThrowIfNull(transaction);

        try
        {
            using var connection = _database.Open();
            using var dbTransaction = connection.BeginTransaction();

            using (var command = CreateCommand(connection, dbTransaction, """
                INSERT INTO transactions (kind, amount, category_id, wallet_id, occurred_on, description)
                VALUES (@kind, @amount, @category_id, @wallet_id, @occurred_on, @description);
                """))
            {
                command.Parameters.AddWithValue("@kind", WriteTransactionKind(transaction.Kind));
                command.Parameters.AddWithValue("@amount", (double)transaction.Amount.Value);
                command.Parameters.AddWithValue("@category_id", transaction.CategoryId);
                command.Parameters.AddWithValue("@wallet_id", transaction.WalletId.HasValue ? transaction.WalletId.Value : DBNull.Value);
                command.Parameters.AddWithValue("@occurred_on", transaction.OccurredOn.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("@description", transaction.Description ?? string.Empty);
                command.ExecuteNonQuery();
            }

            transaction.Id = (int)ReadLastInsertRowId(connection, dbTransaction);
            ApplyWalletChange(connection, dbTransaction, transaction, revert: false);

            dbTransaction.Commit();
            return transaction;
        }
        catch (SqliteException exception)
        {
            throw DataError("Dodanie operacji", exception);
        }
    }

    /// <summary>
    /// Aktualizuje operację: cofa wpływ starej wersji na saldo portfela
    /// i zapisuje nową wersję wraz z jej wpływem.
    /// </summary>
    public void UpdateTransaction(Transaction transaction)
    {
        ArgumentNullException.ThrowIfNull(transaction);

        try
        {
            using var connection = _database.Open();
            using var dbTransaction = connection.BeginTransaction();

            var stored = LoadTransaction(connection, dbTransaction, transaction.Id)
                ?? throw new InvalidOperationException($"Nie znaleziono operacji o identyfikatorze {transaction.Id}.");

            ApplyWalletChange(connection, dbTransaction, stored, revert: true);
            ApplyWalletChange(connection, dbTransaction, transaction, revert: false);

            using (var command = CreateCommand(connection, dbTransaction, """
                UPDATE transactions
                   SET kind = @kind,
                       amount = @amount,
                       category_id = @category_id,
                       wallet_id = @wallet_id,
                       occurred_on = @occurred_on,
                       description = @description
                 WHERE id = @id;
                """))
            {
                command.Parameters.AddWithValue("@kind", WriteTransactionKind(transaction.Kind));
                command.Parameters.AddWithValue("@amount", (double)transaction.Amount.Value);
                command.Parameters.AddWithValue("@category_id", transaction.CategoryId);
                command.Parameters.AddWithValue("@wallet_id", transaction.WalletId.HasValue ? transaction.WalletId.Value : DBNull.Value);
                command.Parameters.AddWithValue("@occurred_on", transaction.OccurredOn.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("@description", transaction.Description ?? string.Empty);
                command.Parameters.AddWithValue("@id", transaction.Id);
                command.ExecuteNonQuery();
            }

            dbTransaction.Commit();
        }
        catch (SqliteException exception)
        {
            throw DataError("Aktualizacja operacji", exception);
        }
    }

    /// <summary>Usuwa operację i cofa jej wpływ na saldo portfela.</summary>
    public void DeleteTransaction(int id)
    {
        try
        {
            using var connection = _database.Open();
            using var dbTransaction = connection.BeginTransaction();

            var stored = LoadTransaction(connection, dbTransaction, id)
                ?? throw new InvalidOperationException($"Nie znaleziono operacji o identyfikatorze {id}.");

            ApplyWalletChange(connection, dbTransaction, stored, revert: true);

            using (var command = CreateCommand(connection, dbTransaction, "DELETE FROM transactions WHERE id = @id;"))
            {
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
            }

            dbTransaction.Commit();
        }
        catch (SqliteException exception)
        {
            throw DataError("Usunięcie operacji", exception);
        }
    }

    #endregion

    #region Cele oszczędnościowe

    /// <summary>Odczytuje wszystkie cele oszczędnościowe.</summary>
    public IReadOnlyList<SavingsGoal> GetGoals()
    {
        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT id, name, target_amount, current_amount, deadline, is_completed
              FROM savings_goals
             ORDER BY is_completed, name;
            """;

        var items = new List<SavingsGoal>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(ReadGoal(reader));
        }

        return items;
    }

    /// <summary>Dodaje cel oszczędnościowy.</summary>
    public SavingsGoal AddGoal(SavingsGoal goal)
    {
        ArgumentNullException.ThrowIfNull(goal);

        try
        {
            using var connection = _database.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO savings_goals (name, target_amount, current_amount, deadline, is_completed)
                VALUES (@name, @target_amount, @current_amount, @deadline, @is_completed);
                """;
            command.Parameters.AddWithValue("@name", goal.Name);
            command.Parameters.AddWithValue("@target_amount", (double)goal.TargetAmount.Value);
            command.Parameters.AddWithValue("@current_amount", (double)goal.CurrentAmount.Value);
            command.Parameters.AddWithValue("@deadline", goal.HasDeadline ? goal.Deadline!.Value.ToString("yyyy-MM-dd") : DBNull.Value);
            command.Parameters.AddWithValue("@is_completed", goal.IsCompleted ? 1 : 0);
            command.ExecuteNonQuery();

            goal.Id = (int)ReadLastInsertRowId(connection);
            return goal;
        }
        catch (SqliteException exception)
        {
            throw DataError("Dodanie celu", exception);
        }
    }

    /// <summary>Aktualizuje cel oszczędnościowy.</summary>
    public void UpdateGoal(SavingsGoal goal)
    {
        ArgumentNullException.ThrowIfNull(goal);

        try
        {
            using var connection = _database.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                UPDATE savings_goals
                   SET name = @name,
                       target_amount = @target_amount,
                       current_amount = @current_amount,
                       deadline = @deadline,
                       is_completed = @is_completed
                 WHERE id = @id;
                """;
            command.Parameters.AddWithValue("@name", goal.Name);
            command.Parameters.AddWithValue("@target_amount", (double)goal.TargetAmount.Value);
            command.Parameters.AddWithValue("@current_amount", (double)goal.CurrentAmount.Value);
            command.Parameters.AddWithValue("@deadline", goal.HasDeadline ? goal.Deadline!.Value.ToString("yyyy-MM-dd") : DBNull.Value);
            command.Parameters.AddWithValue("@is_completed", goal.IsCompleted ? 1 : 0);
            command.Parameters.AddWithValue("@id", goal.Id);
            command.ExecuteNonQuery();
        }
        catch (SqliteException exception)
        {
            throw DataError("Aktualizacja celu", exception);
        }
    }

    /// <summary>Usuwa cel oszczędnościowy wraz z historią wpłat.</summary>
    public void DeleteGoal(int id)
    {
        try
        {
            using var connection = _database.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM savings_goals WHERE id = @id;";
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
        }
        catch (SqliteException exception)
        {
            throw DataError("Usunięcie celu", exception);
        }
    }

    /// <summary>Odczytuje historię wpłat na wskazany cel.</summary>
    public IReadOnlyList<SavingsContribution> GetContributions(int goalId)
    {
        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT id, goal_id, amount, contributed_on, note
              FROM savings_contributions
             WHERE goal_id = @goal_id
             ORDER BY contributed_on DESC, id DESC;
            """;
        command.Parameters.AddWithValue("@goal_id", goalId);

        var items = new List<SavingsContribution>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new SavingsContribution
            {
                Id = ReadInt(reader, "id"),
                GoalId = ReadInt(reader, "goal_id"),
                Amount = Money.Of(ReadDecimal(reader, "amount")),
                ContributedOn = ReadDate(reader, "contributed_on"),
                Note = ReadText(reader, "note")
            });
        }

        return items;
    }

    /// <summary>
    /// Zapisuje wpłatę na cel i aktualizuje jego saldo w tej samej transakcji bazy.
    /// </summary>
    public SavingsGoal AddContribution(SavingsContribution contribution)
    {
        ArgumentNullException.ThrowIfNull(contribution);

        try
        {
            using var connection = _database.Open();
            using var dbTransaction = connection.BeginTransaction();

            var goal = LoadGoal(connection, dbTransaction, contribution.GoalId)
                ?? throw new InvalidOperationException(
                    $"Nie znaleziono celu oszczędnościowego o identyfikatorze {contribution.GoalId}.");

            // Walidacja kwoty wpłaty i przeliczenie postępu celu.
            goal.Apply(contribution.Amount);

            using (var command = CreateCommand(connection, dbTransaction, """
                UPDATE savings_goals
                   SET current_amount = @current_amount,
                       is_completed = @is_completed
                 WHERE id = @id;
                """))
            {
                command.Parameters.AddWithValue("@current_amount", (double)goal.CurrentAmount.Value);
                command.Parameters.AddWithValue("@is_completed", goal.IsCompleted ? 1 : 0);
                command.Parameters.AddWithValue("@id", goal.Id);
                command.ExecuteNonQuery();
            }

            using (var command = CreateCommand(connection, dbTransaction, """
                INSERT INTO savings_contributions (goal_id, amount, contributed_on, note)
                VALUES (@goal_id, @amount, @contributed_on, @note);
                """))
            {
                command.Parameters.AddWithValue("@goal_id", contribution.GoalId);
                command.Parameters.AddWithValue("@amount", (double)contribution.Amount.Value);
                command.Parameters.AddWithValue("@contributed_on", contribution.ContributedOn.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("@note", contribution.Note ?? string.Empty);
                command.ExecuteNonQuery();

                contribution.Id = (int)ReadLastInsertRowId(connection, dbTransaction);
            }

            dbTransaction.Commit();
            return goal;
        }
        catch (SqliteException exception)
        {
            throw DataError("Zapis wpłaty", exception);
        }
    }

    #endregion

    #region Plan budżetu

    /// <summary>Odczytuje planowane kwoty dla wskazanego miesiąca.</summary>
    public IReadOnlyDictionary<int, Money> GetBudgetPlan(string month)
    {
        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT category_id, planned_amount FROM budget_plan WHERE month = @month;";
        command.Parameters.AddWithValue("@month", month);

        var items = new Dictionary<int, Money>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items[ReadInt(reader, "category_id")] = Money.Of(ReadDecimal(reader, "planned_amount"));
        }

        return items;
    }

    /// <summary>Zapisuje plan budżetu na wskazany miesiąc.</summary>
    public void SaveBudgetPlan(string month, IReadOnlyDictionary<int, Money> planned)
    {
        if (string.IsNullOrWhiteSpace(month))
        {
            throw new ArgumentException("Klucz miesiąca nie może być pusty.", nameof(month));
        }

        try
        {
            using var connection = _database.Open();
            using var dbTransaction = connection.BeginTransaction();

            using (var command = CreateCommand(connection, dbTransaction, "DELETE FROM budget_plan WHERE month = @month;"))
            {
                command.Parameters.AddWithValue("@month", month);
                command.ExecuteNonQuery();
            }

            foreach (var entry in planned)
            {
                using var command = CreateCommand(connection, dbTransaction, """
                    INSERT INTO budget_plan (month, category_id, planned_amount)
                    VALUES (@month, @category_id, @planned_amount);
                    """);
                command.Parameters.AddWithValue("@month", month);
                command.Parameters.AddWithValue("@category_id", entry.Key);
                command.Parameters.AddWithValue("@planned_amount", (double)entry.Value.Value);
                command.ExecuteNonQuery();
            }

            dbTransaction.Commit();
        }
        catch (SqliteException exception)
        {
            throw DataError("Zapis planu budżetu", exception);
        }
    }

    /// <summary>Usuwa plan budżetu na wskazany miesiąc.</summary>
    public void DeleteBudgetPlan(string month)
    {
        try
        {
            using var connection = _database.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM budget_plan WHERE month = @month;";
            command.Parameters.AddWithValue("@month", month);
            command.ExecuteNonQuery();
        }
        catch (SqliteException exception)
        {
            throw DataError("Usunięcie planu budżetu", exception);
        }
    }

    #endregion

    #region Metody pomocnicze

    /// <summary>Tworzy polecenie powiązane z aktywną transakcją bazy.</summary>
    private static SqliteCommand CreateCommand(SqliteConnection connection, SqliteTransaction transaction, string sql)
    {
        var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        return command;
    }

    /// <summary>
    /// Odczytuje identyfikator ostatnio wstawionego wiersza.
    /// Funkcja <c>last_insert_rowid()</c> jest zasięgnięta do połączenia,
    /// dlatego należy wywołać ją na tym samym połączeniu, w którym wykonano <c>INSERT</c>.
    /// </summary>
    private static long ReadLastInsertRowId(SqliteConnection connection, SqliteTransaction? transaction = null)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "SELECT last_insert_rowid();";
        return Convert.ToInt64(command.ExecuteScalar(), CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Przenosi wpływ operacji na saldo portfela. Wywołuje metodę polimorficzną
    /// operacji, dzięki czemu wydatek zmniejsza saldo, a przychód je zwiększa.
    /// </summary>
    private static void ApplyWalletChange(
        SqliteConnection connection,
        SqliteTransaction transaction,
        Transaction operation,
        bool revert)
    {
        if (!operation.WalletId.HasValue)
        {
            return;
        }

        var wallet = LoadWallet(connection, transaction, operation.WalletId.Value);
        if (wallet is null)
        {
            return;
        }

        if (revert)
        {
            operation.RevertFrom(wallet);
        }
        else
        {
            operation.ApplyTo(wallet);
        }

        using var command = CreateCommand(connection, transaction, "UPDATE wallets SET balance = @balance WHERE id = @id;");
        command.Parameters.AddWithValue("@balance", (double)wallet.Balance.Value);
        command.Parameters.AddWithValue("@id", wallet.Id);
        command.ExecuteNonQuery();
    }

    /// <summary>Odczytuje portfel w obrębie aktywnej transakcji bazy.</summary>
    private static Wallet? LoadWallet(SqliteConnection connection, SqliteTransaction transaction, int id)
    {
        using var command = CreateCommand(connection, transaction, "SELECT id, name, kind, balance FROM wallets WHERE id = @id;");
        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();
        return reader.Read() ? ReadWallet(reader) : null;
    }

    /// <summary>Odczytuje operację w obrębie aktywnej transakcji bazy.</summary>
    private static Transaction? LoadTransaction(SqliteConnection connection, SqliteTransaction transaction, int id)
    {
        using var command = CreateCommand(connection, transaction, """
            SELECT id, kind, amount, category_id, wallet_id, occurred_on, description
              FROM transactions
             WHERE id = @id;
            """);
        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();
        return reader.Read() ? ReadTransaction(reader) : null;
    }

    /// <summary>Odczytuje cel oszczędnościowy w obrębie aktywnej transakcji bazy.</summary>
    private static SavingsGoal? LoadGoal(SqliteConnection connection, SqliteTransaction transaction, int id)
    {
        using var command = CreateCommand(connection, transaction, """
            SELECT id, name, target_amount, current_amount, deadline, is_completed
              FROM savings_goals
             WHERE id = @id;
            """);
        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();
        return reader.Read() ? ReadGoal(reader) : null;
    }

    /// <summary>Buduje portfel z wiersza wyniku zapytania.</summary>
    private static Wallet ReadWallet(SqliteDataReader reader)
    {
        var wallet = new Wallet(ReadText(reader, "name"))
        {
            Id = ReadInt(reader, "id"),
            Balance = Money.Of(ReadDecimal(reader, "balance"))
        };

        if (Enum.TryParse<WalletType>(ReadText(reader, "kind"), out var kind))
        {
            wallet.Type = kind;
        }

        return wallet;
    }

    /// <summary>
    /// Buduje operację z wiersza wyniku zapytania, odtwarzając konkretny typ
    /// (<see cref="Expense"/> albo <see cref="Income"/>) na podstawie kolumny <c>kind</c>.
    /// </summary>
    private static Transaction ReadTransaction(SqliteDataReader reader)
    {
        var amount = Money.Positive(ReadDecimal(reader, "amount"));
        var categoryId = ReadInt(reader, "category_id");
        var walletId = ReadNullableInt(reader, "wallet_id");
        var occurredOn = ReadDate(reader, "occurred_on");
        var description = ReadText(reader, "description");

        Transaction transaction = ReadText(reader, "kind") == "income"
            ? new Income(amount, categoryId, occurredOn, description, walletId)
            : new Expense(amount, categoryId, occurredOn, description, walletId);

        transaction.Id = ReadInt(reader, "id");
        return transaction;
    }

    /// <summary>Buduje cel oszczędnościowy z wiersza wyniku zapytania.</summary>
    private static SavingsGoal ReadGoal(SqliteDataReader reader) => new()
    {
        Id = ReadInt(reader, "id"),
        Name = ReadText(reader, "name"),
        TargetAmount = Money.Of(ReadDecimal(reader, "target_amount")),
        CurrentAmount = Money.Of(ReadDecimal(reader, "current_amount")),
        Deadline = ReadNullableDate(reader, "deadline"),
        IsCompleted = ReadInt(reader, "is_completed") != 0
    };

    /// <summary>Odczytuje liczbę całkowitą z kolumny wyniku zapytania.</summary>
    private static int ReadInt(SqliteDataReader reader, string column)
        => reader.GetInt32(reader.GetOrdinal(column));

    /// <summary>Odczytuje opcjonalną liczbę całkowitą z kolumny wyniku zapytania.</summary>
    private static int? ReadNullableInt(SqliteDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetInt32(ordinal);
    }

    /// <summary>Odczytuje kwotę jako <see cref="decimal"/>.</summary>
    private static decimal ReadDecimal(SqliteDataReader reader, string column)
        => Convert.ToDecimal(reader.GetValue(reader.GetOrdinal(column)), CultureInfo.InvariantCulture);

    /// <summary>Odczytuje datę zapisaną w formacie ISO-8601.</summary>
    private static DateTime ReadDate(SqliteDataReader reader, string column)
    {
        var value = reader.GetValue(reader.GetOrdinal(column));
        return value is string text
            ? DateTime.Parse(text, CultureInfo.InvariantCulture)
            : Convert.ToDateTime(value, CultureInfo.InvariantCulture);
    }

    /// <summary>Odczytuje opcjonalną datę.</summary>
    private static DateTime? ReadNullableDate(SqliteDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        if (reader.IsDBNull(ordinal))
        {
            return null;
        }

        var value = reader.GetValue(ordinal);
        return value is string text
            ? DateTime.Parse(text, CultureInfo.InvariantCulture)
            : Convert.ToDateTime(value, CultureInfo.InvariantCulture);
    }

    /// <summary>Odczytuje tekst (w razie NULL zwraca pusty ciąg).</summary>
    private static string ReadText(SqliteDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? string.Empty : reader.GetString(ordinal);
    }

    /// <summary>Odczytuje rodzaj kategorii z kolumny <c>kind</c>.</summary>
    private static CategoryKind ReadCategoryKind(SqliteDataReader reader)
        => ReadText(reader, "kind") == "income" ? CategoryKind.Income : CategoryKind.Expense;

    /// <summary>Zapisuje rodzaj kategorii w postaci tekstowej.</summary>
    private static string WriteCategoryKind(CategoryKind kind)
        => kind == CategoryKind.Income ? "income" : "expense";

    /// <summary>Zapisuje rodzaj operacji w postaci tekstowej.</summary>
    private static string WriteTransactionKind(TransactionKind kind)
        => kind == TransactionKind.Income ? "income" : "expense";

    /// <summary>
    /// Zamienia wyjątek bazy na komunikat zrozumiały dla użytkownika aplikacji.
    /// </summary>
    private static InvalidOperationException DataError(string operation, SqliteException exception)
    {
        var reason = exception.SqliteErrorCode == 19
            ? "Rekord jest powiązany z innymi danymi — zmień lub usuń je najpierw."
            : "Błąd bazy danych.";

        return new InvalidOperationException($"{operation} nie powiodło się. {reason}", exception);
    }

    #endregion
}
