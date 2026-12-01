using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Models;
using Microsoft.Data.Sqlite;

namespace HomeBudgetManager.Core.Data;

/// <summary>
/// Repozytorium cyklicznych płatności (np. czynsz najmu co pierwszego dnia miesiąca).
/// </summary>
public sealed class RecurringPaymentRepository : Repository<RecurringPayment>
{
    /// <summary>Tworzy repozytorium cyklicznych płatności.</summary>
    public RecurringPaymentRepository(SqliteDatabase database)
        : base(database)
    {
    }

    /// <inheritdoc />
    protected override string TableName => "recurring_payments";

    /// <inheritdoc />
    protected override string InsertSql => """
        INSERT INTO recurring_payments (name, amount, category_id, wallet_id, day_of_month, start_date, is_active, description)
        VALUES (@name, @amount, @category_id, @wallet_id, @day_of_month, @start_date, @is_active, @description);
        """;

    /// <inheritdoc />
    protected override string UpdateSql => """
        UPDATE recurring_payments
           SET name = @name,
               amount = @amount,
               category_id = @category_id,
               wallet_id = @wallet_id,
               day_of_month = @day_of_month,
               start_date = @start_date,
               is_active = @is_active,
               description = @description
         WHERE id = @id;
        """;

    /// <summary>Odczytuje wyłącznie aktywne płatności cykliczne.</summary>
    public OperationResult<IReadOnlyList<RecurringPayment>> GetActive()
    {
        try
        {
            using var connection = Database.OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT * FROM recurring_payments
                 WHERE is_active = 1
                 ORDER BY day_of_month, name;
                """;

            var items = new List<RecurringPayment>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                items.Add(MapRow(reader));
            }

            return OperationResult<IReadOnlyList<RecurringPayment>>.Ok(items);
        }
        catch (SqliteException exception)
        {
            LogWriter.Error("Odczyt aktywnych płatności cyklicznych nie powiódł się.", exception);
            return OperationResult<IReadOnlyList<RecurringPayment>>.Fail(exception);
        }
    }

    /// <inheritdoc />
    protected override void BindInsert(SqliteCommand command, RecurringPayment entity)
    {
        command.Parameters.AddWithValue("@name", entity.Name);
        command.Parameters.AddWithValue("@amount", (double)entity.Amount.Value);
        command.Parameters.AddWithValue("@category_id", entity.CategoryId);
        command.Parameters.AddWithValue("@wallet_id", entity.WalletId.HasValue ? entity.WalletId.Value : DBNull.Value);
        command.Parameters.AddWithValue("@day_of_month", entity.DayOfMonth);
        command.Parameters.AddWithValue("@start_date", entity.StartDate.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("@is_active", entity.IsActive ? 1 : 0);
        command.Parameters.AddWithValue("@description", entity.Description ?? string.Empty);
    }

    /// <inheritdoc />
    protected override void BindUpdate(SqliteCommand command, RecurringPayment entity)
    {
        BindInsert(command, entity);
        command.Parameters.AddWithValue("@id", entity.Id);
    }

    /// <inheritdoc />
    protected override RecurringPayment MapRow(SqliteDataReader reader) => new()
    {
        Id = reader.GetInt32("id"),
        Name = reader.GetText("name"),
        Amount = Money.Of(reader.GetDecimal("amount")),
        CategoryId = reader.GetInt32("category_id"),
        WalletId = reader.GetNullableInt32("wallet_id"),
        DayOfMonth = reader.GetInt32("day_of_month"),
        StartDate = reader.GetDate("start_date"),
        IsActive = reader.GetInt32("is_active") != 0,
        Description = reader.GetText("description")
    };

    /// <inheritdoc />
    protected override void SetId(RecurringPayment entity, int id) => entity.Id = id;

    /// <inheritdoc />
    protected override int GetId(RecurringPayment entity) => entity.Id;
}
