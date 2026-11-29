using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Models;
using Microsoft.Data.Sqlite;

namespace HomeBudgetManager.Core.Data;

/// <summary>
/// Repozytorium celów oszczędnościowych. Obsługuje również wpłaty —
/// zapis wpłaty i aktualizacja salda celu odbywają się w jednej transakcji.
/// </summary>
public sealed class SavingsGoalRepository : Repository<SavingsGoal>
{
    /// <summary>Tworzy repozytorium celów oszczędnościowych.</summary>
    public SavingsGoalRepository(SqliteDatabase database)
        : base(database)
    {
    }

    /// <inheritdoc />
    protected override string TableName => "savings_goals";

    /// <inheritdoc />
    protected override string InsertSql => """
        INSERT INTO savings_goals (name, target_amount, current_amount, deadline, wallet_id, is_completed)
        VALUES (@name, @target_amount, @current_amount, @deadline, @wallet_id, @is_completed);
        """;

    /// <inheritdoc />
    protected override string UpdateSql => """
        UPDATE savings_goals
           SET name = @name,
               target_amount = @target_amount,
               current_amount = @current_amount,
               deadline = @deadline,
               wallet_id = @wallet_id,
               is_completed = @is_completed
         WHERE id = @id;
        """;

    /// <summary>
    /// Zapisuje wpłatę na cel i aktualizuje jego saldo w tej samej transakcji.
    /// </summary>
    public OperationResult<SavingsGoal> AddContribution(SavingsContribution contribution)
    {
        ArgumentNullException.ThrowIfNull(contribution);
        try
        {
            using var connection = Database.OpenConnection();
            using var transaction = connection.BeginTransaction();

            SavingsGoal? goal;
            using (var select = connection.CreateCommand())
            {
                select.Transaction = transaction;
                select.CommandText = "SELECT * FROM savings_goals WHERE id = @id;";
                select.Parameters.AddWithValue("@id", contribution.GoalId);

                using var reader = select.ExecuteReader();
                goal = reader.Read() ? MapRow(reader) : null;
            }

            if (goal is null)
            {
                transaction.Rollback();
                return OperationResult<SavingsGoal>.Fail($"Nie znaleziono celu o identyfikatorze {contribution.GoalId}.");
            }

            try
            {
                goal.Apply(contribution.Amount);
            }
            catch (ArgumentException exception)
            {
                transaction.Rollback();
                return OperationResult<SavingsGoal>.Fail(exception.Message);
            }
            catch (InvalidOperationException exception)
            {
                transaction.Rollback();
                return OperationResult<SavingsGoal>.Fail(exception.Message);
            }

            using (var update = connection.CreateCommand())
            {
                update.Transaction = transaction;
                update.CommandText = """
                    UPDATE savings_goals
                       SET current_amount = @current_amount,
                           is_completed = @is_completed
                     WHERE id = @id;
                    """;
                update.Parameters.AddWithValue("@current_amount", (double)goal.CurrentAmount.Value);
                update.Parameters.AddWithValue("@is_completed", goal.IsCompleted ? 1 : 0);
                update.Parameters.AddWithValue("@id", goal.Id);
                update.ExecuteNonQuery();
            }

            using (var insert = connection.CreateCommand())
            {
                insert.Transaction = transaction;
                insert.CommandText = """
                    INSERT INTO savings_contributions (goal_id, amount, contributed_on, note)
                    VALUES (@goal_id, @amount, @contributed_on, @note);
                    """;
                insert.Parameters.AddWithValue("@goal_id", contribution.GoalId);
                insert.Parameters.AddWithValue("@amount", (double)contribution.Amount.Value);
                insert.Parameters.AddWithValue("@contributed_on", contribution.ContributedOn.ToString("yyyy-MM-dd"));
                insert.Parameters.AddWithValue("@note", contribution.Note ?? string.Empty);
                insert.ExecuteNonQuery();
                contribution.Id = (int)Database.GetLastInsertRowId(connection);
            }

            transaction.Commit();
            return OperationResult<SavingsGoal>.Ok(goal);
        }
        catch (SqliteException exception)
        {
            LogWriter.Error("Zapis wpłaty na cel oszczędnościowy nie powiódł się.", exception);
            return OperationResult<SavingsGoal>.Fail(exception);
        }
    }

    /// <summary>Odczytuje historię wpłat na wskazany cel.</summary>
    public OperationResult<IReadOnlyList<SavingsContribution>> GetContributions(int goalId)
    {
        try
        {
            using var connection = Database.OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT * FROM savings_contributions
                 WHERE goal_id = @goal_id
                 ORDER BY contributed_on DESC, id DESC;
                """;
            command.Parameters.AddWithValue("@goal_id", goalId);

            var items = new List<SavingsContribution>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                items.Add(MapContribution(reader));
            }

            return OperationResult<IReadOnlyList<SavingsContribution>>.Ok(items);
        }
        catch (SqliteException exception)
        {
            LogWriter.Error("Odczyt wpłat nie powiódł się.", exception);
            return OperationResult<IReadOnlyList<SavingsContribution>>.Fail(exception);
        }
    }

    /// <inheritdoc />
    protected override void BindInsert(SqliteCommand command, SavingsGoal entity)
    {
        command.Parameters.AddWithValue("@name", entity.Name);
        command.Parameters.AddWithValue("@target_amount", (double)entity.TargetAmount.Value);
        command.Parameters.AddWithValue("@current_amount", (double)entity.CurrentAmount.Value);
        command.Parameters.AddWithValue("@deadline", entity.HasDeadline ? entity.Deadline!.Value.ToString("yyyy-MM-dd") : (object)DBNull.Value);
        command.Parameters.AddWithValue("@wallet_id", entity.WalletId.HasValue ? entity.WalletId.Value : DBNull.Value);
        command.Parameters.AddWithValue("@is_completed", entity.IsCompleted ? 1 : 0);
    }

    /// <inheritdoc />
    protected override void BindUpdate(SqliteCommand command, SavingsGoal entity)
    {
        BindInsert(command, entity);
        command.Parameters.AddWithValue("@id", entity.Id);
    }

    /// <inheritdoc />
    protected override SavingsGoal MapRow(SqliteDataReader reader)
    {
        var goal = new SavingsGoal
        {
            Id = reader.GetInt32("id"),
            Name = reader.GetText("name"),
            TargetAmount = Money.Of(reader.GetDecimal("target_amount")),
            CurrentAmount = Money.Of(reader.GetDecimal("current_amount")),
            Deadline = reader.GetNullableDate("deadline"),
            WalletId = reader.GetNullableInt32("wallet_id"),
            IsCompleted = reader.GetInt32("is_completed") != 0
        };

        return goal;
    }

    /// <summary>Buduje wpłatę z wiersza tabeli <c>savings_contributions</c>.</summary>
    private static SavingsContribution MapContribution(SqliteDataReader reader) => new()
    {
        Id = reader.GetInt32("id"),
        GoalId = reader.GetInt32("goal_id"),
        Amount = Money.Of(reader.GetDecimal("amount")),
        ContributedOn = reader.GetDate("contributed_on"),
        Note = reader.GetText("note")
    };

    /// <inheritdoc />
    protected override void SetId(SavingsGoal entity, int id) => entity.Id = id;

    /// <inheritdoc />
    protected override int GetId(SavingsGoal entity) => entity.Id;
}
