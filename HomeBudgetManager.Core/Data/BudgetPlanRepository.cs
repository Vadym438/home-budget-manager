using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Models;
using Microsoft.Data.Sqlite;

namespace HomeBudgetManager.Core.Data;

/// <summary>
/// Repozytorium planów budżetu. Plan i jego pozycje są zapisywane w jednej transakcji,
/// dzięki czemu plan nigdy nie istnieje bez kompletu pozycji.
/// </summary>
public sealed class BudgetPlanRepository : Repository<BudgetPlan>
{
    /// <summary>Tworzy repozytorium planów budżetu.</summary>
    public BudgetPlanRepository(SqliteDatabase database)
        : base(database)
    {
    }

    /// <inheritdoc />
    protected override string TableName => "budget_plans";

    /// <inheritdoc />
    protected override string InsertSql => """
        INSERT INTO budget_plans (month, total_planned)
        VALUES (@month, @total_planned);
        """;

    /// <inheritdoc />
    protected override string UpdateSql => """
        UPDATE budget_plans
           SET month = @month,
               total_planned = @total_planned
         WHERE id = @id;
        """;

    /// <inheritdoc />
    public override OperationResult<BudgetPlan> Insert(BudgetPlan entity)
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
                command.Parameters.AddWithValue("@month", entity.Month);
                command.Parameters.AddWithValue("@total_planned", (double)entity.TotalPlanned.Value);
                command.ExecuteNonQuery();
                entity.Id = (int)Database.GetLastInsertRowId(connection);
            }

            SaveItems(connection, transaction, entity);
            transaction.Commit();
            return OperationResult<BudgetPlan>.Ok(entity);
        }
        catch (SqliteException exception)
        {
            LogWriter.Error("Zapis planu budżetu nie powiódł się.", exception);
            return OperationResult<BudgetPlan>.Fail(exception);
        }
    }

    /// <inheritdoc />
    public override OperationResult<BudgetPlan> Update(BudgetPlan entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        try
        {
            using var connection = Database.OpenConnection();
            using var transaction = connection.BeginTransaction();

            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = UpdateSql;
                command.Parameters.AddWithValue("@month", entity.Month);
                command.Parameters.AddWithValue("@total_planned", (double)entity.TotalPlanned.Value);
                command.Parameters.AddWithValue("@id", entity.Id);
                command.ExecuteNonQuery();
            }

            SaveItems(connection, transaction, entity);
            transaction.Commit();
            return OperationResult<BudgetPlan>.Ok(entity);
        }
        catch (SqliteException exception)
        {
            LogWriter.Error("Aktualizacja planu budżetu nie powiodła się.", exception);
            return OperationResult<BudgetPlan>.Fail(exception);
        }
    }

    /// <summary>Odczytuje plan wraz z pozycjami.</summary>
    public override OperationResult<BudgetPlan?> GetById(int id)
    {
        var result = base.GetById(id);
        if (!result.Success || result.Value is null)
        {
            return result;
        }

        var plan = result.Value;
        using var connection = Database.OpenConnection();
        LoadItems(connection, plan);
        return OperationResult<BudgetPlan?>.Ok(plan);
    }

    /// <summary>
    /// Odczytuje plan budżetu na wskazany miesiąc wraz z pozycjami.
    /// Brak planu nie jest błędem — wynik kończy się wtedy powodzeniem
    /// bez wartości.
    /// </summary>
    public OperationResult<BudgetPlan?> GetByMonth(string month)
    {
        if (string.IsNullOrWhiteSpace(month))
        {
            return OperationResult<BudgetPlan?>.Fail("Klucz miesiąca nie może być pusty.");
        }

        try
        {
            using var connection = Database.OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM budget_plans WHERE month = @month;";
            command.Parameters.AddWithValue("@month", month);

            BudgetPlan? plan;
            using (var reader = command.ExecuteReader())
            {
                plan = reader.Read()
                    ? new BudgetPlan(reader.GetText("month")) { Id = reader.GetInt32("id") }
                    : null;
            }

            if (plan is null)
            {
                return OperationResult<BudgetPlan?>.Ok(null);
            }

            LoadItems(connection, plan);
            return OperationResult<BudgetPlan?>.Ok(plan);
        }
        catch (SqliteException exception)
        {
            LogWriter.Error("Odczyt planu budżetu nie powiódł się.", exception);
            return OperationResult<BudgetPlan?>.Fail(exception);
        }
    }

    /// <inheritdoc />
    /// <remarks>
    /// W przeciwieństwie do metody bazowej wczytuje również pozycje planu,
    /// aby każdy zwrócony plan był kompletny.
    /// </remarks>
    public override OperationResult<IReadOnlyList<BudgetPlan>> GetAll()
    {
        var result = base.GetAll();
        if (!result.Success || result.Value is null)
        {
            return result;
        }

        using var connection = Database.OpenConnection();
        foreach (var plan in result.Value)
        {
            LoadItems(connection, plan);
        }

        return result;
    }

    /// <inheritdoc />
    protected override void BindInsert(SqliteCommand command, BudgetPlan entity)
    {
        command.Parameters.AddWithValue("@month", entity.Month);
        command.Parameters.AddWithValue("@total_planned", (double)entity.TotalPlanned.Value);
    }

    /// <inheritdoc />
    protected override void BindUpdate(SqliteCommand command, BudgetPlan entity)
    {
        BindInsert(command, entity);
        command.Parameters.AddWithValue("@id", entity.Id);
    }

    /// <inheritdoc />
    protected override BudgetPlan MapRow(SqliteDataReader reader) => new(reader.GetText("month"))
    {
        Id = reader.GetInt32("id")
    };

    /// <inheritdoc />
    protected override void SetId(BudgetPlan entity, int id) => entity.Id = id;

    /// <inheritdoc />
    protected override int GetId(BudgetPlan entity) => entity.Id;

    /// <summary>
    /// Synchronizuje pozycje planu z bazą: usuwa pozycje, których nie ma już w planie,
    /// aktualizuje istniejące i dodaje nowe. Dzięki temu ponowny zapis planu
    /// wczytanego z bazy nie narusza ograniczenia unikalności pary (plan, kategoria).
    /// </summary>
    private void SaveItems(SqliteConnection connection, SqliteTransaction transaction, BudgetPlan plan)
    {
        var categories = plan.Items.Select(item => item.CategoryId).Distinct().ToList();

        using (var delete = connection.CreateCommand())
        {
            delete.Transaction = transaction;
            var placeholders = string.Join(", ", categories.Select((_, index) => $"@c{index}"));
            delete.CommandText = categories.Count == 0
                ? "DELETE FROM budget_plan_items WHERE plan_id = @plan_id;"
                : $"DELETE FROM budget_plan_items WHERE plan_id = @plan_id AND category_id NOT IN ({placeholders});";
            delete.Parameters.AddWithValue("@plan_id", plan.Id);
            for (var index = 0; index < categories.Count; index++)
            {
                delete.Parameters.AddWithValue($"@c{index}", categories[index]);
            }

            delete.ExecuteNonQuery();
        }

        foreach (var item in plan.Items)
        {
            using var update = connection.CreateCommand();
            update.Transaction = transaction;
            update.CommandText = """
                UPDATE budget_plan_items
                   SET planned_amount = @planned_amount
                 WHERE plan_id = @plan_id AND category_id = @category_id;
                """;
            update.Parameters.AddWithValue("@planned_amount", (double)item.PlannedAmount.Value);
            update.Parameters.AddWithValue("@plan_id", plan.Id);
            update.Parameters.AddWithValue("@category_id", item.CategoryId);

            if (update.ExecuteNonQuery() > 0)
            {
                item.Id = FindItemId(connection, transaction, plan.Id, item.CategoryId);
                continue;
            }

            using var insert = connection.CreateCommand();
            insert.Transaction = transaction;
            insert.CommandText = """
                INSERT INTO budget_plan_items (plan_id, category_id, planned_amount)
                VALUES (@plan_id, @category_id, @planned_amount);
                """;
            insert.Parameters.AddWithValue("@plan_id", plan.Id);
            insert.Parameters.AddWithValue("@category_id", item.CategoryId);
            insert.Parameters.AddWithValue("@planned_amount", (double)item.PlannedAmount.Value);
            insert.ExecuteNonQuery();
            item.Id = (int)Database.GetLastInsertRowId(connection);
        }
    }

    /// <summary>Odczytuje identyfikator pozycji planu dla wskazanej kategorii.</summary>
    private static int FindItemId(SqliteConnection connection, SqliteTransaction transaction, int planId, int categoryId)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "SELECT id FROM budget_plan_items WHERE plan_id = @plan_id AND category_id = @category_id;";
        command.Parameters.AddWithValue("@plan_id", planId);
        command.Parameters.AddWithValue("@category_id", categoryId);
        return Convert.ToInt32(command.ExecuteScalar(), System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>Wczytuje pozycje planu do kolekcji encji.</summary>
    private static void LoadItems(SqliteConnection connection, BudgetPlan plan)
    {
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT * FROM budget_plan_items
             WHERE plan_id = @plan_id
             ORDER BY category_id;
            """;
        command.Parameters.AddWithValue("@plan_id", plan.Id);

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            plan.AddItem(new BudgetPlanItem(
                reader.GetInt32("plan_id"),
                reader.GetInt32("category_id"),
                Money.Of(reader.GetDecimal("planned_amount")))
            {
                Id = reader.GetInt32("id")
            });
        }
    }
}
