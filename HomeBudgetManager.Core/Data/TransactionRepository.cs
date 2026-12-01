using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Models;
using Microsoft.Data.Sqlite;

namespace HomeBudgetManager.Core.Data;

/// <summary>
/// Repozytorium transakcji. Mapowanie wiersza na obiekt odtwarza konkretny typ
/// (<see cref="Expense"/> lub <see cref="Income"/>) na podstawie kolumny <c>type</c>.
/// Każda zmiana operacji koryguje saldo powiązanego portfela w tej samej transakcji.
/// </summary>
public sealed class TransactionRepository : Repository<Transaction>
{
    /// <summary>Tworzy repozytorium transakcji.</summary>
    public TransactionRepository(SqliteDatabase database)
        : base(database)
    {
    }

    /// <inheritdoc />
    protected override string TableName => "transactions";

    /// <inheritdoc />
    protected override string InsertSql => """
        INSERT INTO transactions (type, amount, category_id, wallet_id, occurred_on, description, note)
        VALUES (@type, @amount, @category_id, @wallet_id, @occurred_on, @description, @note);
        """;

    /// <inheritdoc />
    protected override string UpdateSql => """
        UPDATE transactions
           SET type = @type,
               amount = @amount,
               category_id = @category_id,
               wallet_id = @wallet_id,
               occurred_on = @occurred_on,
               description = @description,
               note = @note
         WHERE id = @id;
        """;

    /// <summary>
    /// Dodaje operację i — gdy wskazano portfel — koryguje jego saldo
    /// w tej samej transakcji bazy danych.
    /// </summary>
    public override OperationResult<Transaction> Insert(Transaction entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        try
        {
            using var connection = Database.OpenConnection();
            using var transaction = connection.BeginTransaction();

            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = InsertSql;
                BindInsert(command, entity);
                command.ExecuteNonQuery();
            }

            entity.Id = (int)Database.GetLastInsertRowId(connection);
            AdjustBalance(connection, transaction, entity.WalletId, entity.SignedValue);

            transaction.Commit();
            return OperationResult<Transaction>.Ok(entity);
        }
        catch (SqliteException exception)
        {
            LogWriter.Error("Dodanie operacji nie powiodło się.", exception);
            return OperationResult<Transaction>.Fail(exception);
        }
    }

    /// <summary>
    /// Aktualizuje operację i koryguje saldo portfela o różnicę między
    /// poprzednią a nową wartością operacji.
    /// </summary>
    public override OperationResult<Transaction> Update(Transaction entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        try
        {
            using var connection = Database.OpenConnection();
            using var transaction = connection.BeginTransaction();

            var stored = ReadStored(connection, transaction, entity.Id);
            if (stored is null)
            {
                transaction.Rollback();
                return OperationResult<Transaction>.Fail($"Nie znaleziono operacji o identyfikatorze {entity.Id}.");
            }

            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = UpdateSql;
                BindUpdate(command, entity);
                command.ExecuteNonQuery();
            }

            if (stored.WalletId == entity.WalletId)
            {
                AdjustBalance(connection, transaction, entity.WalletId, entity.SignedValue - stored.SignedValue);
            }
            else
            {
                AdjustBalance(connection, transaction, stored.WalletId, -stored.SignedValue);
                AdjustBalance(connection, transaction, entity.WalletId, entity.SignedValue);
            }

            transaction.Commit();
            return OperationResult<Transaction>.Ok(entity);
        }
        catch (SqliteException exception)
        {
            LogWriter.Error("Aktualizacja operacji nie powiodła się.", exception);
            return OperationResult<Transaction>.Fail(exception);
        }
    }

    /// <summary>Usuwa operację i cofa jej wpływ na saldo portfela.</summary>
    public override OperationResult<bool> Delete(int id)
    {
        try
        {
            using var connection = Database.OpenConnection();
            using var transaction = connection.BeginTransaction();

            var stored = ReadStored(connection, transaction, id);
            if (stored is null)
            {
                transaction.Rollback();
                return OperationResult<bool>.Ok(false);
            }

            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = "DELETE FROM transactions WHERE id = @id;";
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
            }

            AdjustBalance(connection, transaction, stored.WalletId, -stored.SignedValue);

            transaction.Commit();
            return OperationResult<bool>.Ok(true);
        }
        catch (SqliteException exception)
        {
            LogWriter.Error("Usunięcie operacji nie powiodło się.", exception);
            return OperationResult<bool>.Fail(exception);
        }
    }

    /// <summary>Odczytuje operacje z wybranego przedziału czasowego.</summary>
    public OperationResult<IReadOnlyList<Transaction>> GetByPeriod(Period period)
    {
        ArgumentNullException.ThrowIfNull(period);
        try
        {
            using var connection = Database.OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT * FROM transactions
                 WHERE occurred_on BETWEEN @from AND @to
                 ORDER BY occurred_on DESC, id DESC;
                """;
            command.Parameters.AddWithValue("@from", period.From.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@to", period.To.ToString("yyyy-MM-dd"));

            var items = new List<Transaction>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                items.Add(MapRow(reader));
            }

            return OperationResult<IReadOnlyList<Transaction>>.Ok(items);
        }
        catch (SqliteException exception)
        {
            LogWriter.Error("Odczyt transakcji z przedziału czasowego nie powiódł się.", exception);
            return OperationResult<IReadOnlyList<Transaction>>.Fail(exception);
        }
    }

    /// <summary>Odczytuje operacje przypisane do jednej kategorii.</summary>
    public OperationResult<IReadOnlyList<Transaction>> GetByCategory(int categoryId)
    {
        try
        {
            using var connection = Database.OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT * FROM transactions
                 WHERE category_id = @category_id
                 ORDER BY occurred_on DESC, id DESC;
                """;
            command.Parameters.AddWithValue("@category_id", categoryId);

            var items = new List<Transaction>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                items.Add(MapRow(reader));
            }

            return OperationResult<IReadOnlyList<Transaction>>.Ok(items);
        }
        catch (SqliteException exception)
        {
            LogWriter.Error("Odczyt transakcji dla kategorii nie powiódł się.", exception);
            return OperationResult<IReadOnlyList<Transaction>>.Fail(exception);
        }
    }

    /// <inheritdoc />
    protected override void BindInsert(SqliteCommand command, Transaction entity)
    {
        command.Parameters.AddWithValue("@type", entity.Kind == TransactionKind.Income ? "income" : "expense");
        command.Parameters.AddWithValue("@amount", (double)entity.Amount.Value);
        command.Parameters.AddWithValue("@category_id", entity.CategoryId);
        command.Parameters.AddWithValue("@wallet_id", entity.WalletId.HasValue ? entity.WalletId.Value : DBNull.Value);
        command.Parameters.AddWithValue("@occurred_on", entity.OccurredOn.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("@description", entity.Description ?? string.Empty);
        command.Parameters.AddWithValue("@note", entity.Note ?? string.Empty);
    }

    /// <inheritdoc />
    protected override void BindUpdate(SqliteCommand command, Transaction entity)
    {
        BindInsert(command, entity);
        command.Parameters.AddWithValue("@id", entity.Id);
    }

    /// <inheritdoc />
    protected override Transaction MapRow(SqliteDataReader reader)
    {
        var amount = Money.Positive(reader.GetDecimal("amount"));
        var categoryId = reader.GetInt32("category_id");
        var walletId = reader.GetNullableInt32("wallet_id");
        var occurredOn = reader.GetDate("occurred_on");
        var description = reader.GetText("description");
        var note = reader.GetText("note");
        var kind = reader.GetText("type") == "income" ? TransactionKind.Income : TransactionKind.Expense;

        Transaction transaction = kind == TransactionKind.Income
            ? new Income(amount, categoryId, occurredOn, description, walletId)
            : new Expense(amount, categoryId, occurredOn, description, walletId);

        transaction.Id = reader.GetInt32("id");
        transaction.Note = note;
        return transaction;
    }

    /// <inheritdoc />
    protected override void SetId(Transaction entity, int id) => entity.Id = id;

    /// <inheritdoc />
    protected override int GetId(Transaction entity) => entity.Id;

    /// <summary>
    /// Dodaje kwotę ze znakiem do salda portfela. Kwota ujemna zmniejsza saldo.
    /// </summary>
    private static void AdjustBalance(
        SqliteConnection connection,
        SqliteTransaction transaction,
        int? walletId,
        decimal delta)
    {
        if (!walletId.HasValue || delta == 0m)
        {
            return;
        }

        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "UPDATE wallets SET balance = balance + @delta WHERE id = @id;";
        command.Parameters.AddWithValue("@delta", (double)delta);
        command.Parameters.AddWithValue("@id", walletId.Value);
        command.ExecuteNonQuery();
    }

    /// <summary>
    /// Odczytuje zapisane dane operacji — potrzebne do wyliczenia różnicy salda.
    /// </summary>
    private static StoredTransaction? ReadStored(
        SqliteConnection connection,
        SqliteTransaction transaction,
        int id)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "SELECT type, amount, wallet_id FROM transactions WHERE id = @id;";
        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        var sign = reader.GetText("type") == "income" ? 1 : -1;
        var amount = reader.GetDecimal("amount");

        return new StoredTransaction(sign * amount, reader.GetNullableInt32("wallet_id"));
    }

    /// <summary>Dane operacji odczytane z bazy — używane przy korekcie salda.</summary>
    private sealed record StoredTransaction(decimal SignedValue, int? WalletId);
}
