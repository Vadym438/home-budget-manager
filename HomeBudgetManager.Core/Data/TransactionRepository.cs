using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Models;
using Microsoft.Data.Sqlite;

namespace HomeBudgetManager.Core.Data;

/// <summary>
/// Repozytorium transakcji. Mapowanie wiersza na obiekt odtwarza konkretny typ
/// (<see cref="Expense"/> lub <see cref="Income"/>) na podstawie kolumny <c>type</c>.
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
}
