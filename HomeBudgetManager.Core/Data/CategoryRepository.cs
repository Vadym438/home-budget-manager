using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Models;
using Microsoft.Data.Sqlite;

namespace HomeBudgetManager.Core.Data;

/// <summary>
/// Repozytorium kategorii. Mapowanie wiersza na obiekt odtwarza konkretny typ
/// (<see cref="ExpenseCategory"/> lub <see cref="IncomeCategory"/>) na podstawie kolumny <c>type</c>.
/// </summary>
public sealed class CategoryRepository : Repository<Category>
{
    /// <summary>Tworzy repozytorium kategorii.</summary>
    public CategoryRepository(SqliteDatabase database)
        : base(database)
    {
    }

    /// <inheritdoc />
    protected override string TableName => "categories";

    /// <inheritdoc />
    protected override string InsertSql => """
        INSERT INTO categories (name, type, parent_id, color, is_archived)
        VALUES (@name, @type, @parent_id, @color, @is_archived);
        """;

    /// <inheritdoc />
    protected override string UpdateSql => """
        UPDATE categories
           SET name = @name,
               type = @type,
               parent_id = @parent_id,
               color = @color,
               is_archived = @is_archived
         WHERE id = @id;
        """;

    /// <summary>Odczytuje kategorie danego rodzaju.</summary>
    public OperationResult<IReadOnlyList<Category>> GetByKind(CategoryKind kind)
    {
        try
        {
            using var connection = Database.OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT * FROM categories
                 WHERE type = @type
                 ORDER BY name;
                """;
            command.Parameters.AddWithValue("@type", kind == CategoryKind.Income ? "income" : "expense");

            var items = new List<Category>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                items.Add(MapRow(reader));
            }

            return OperationResult<IReadOnlyList<Category>>.Ok(items);
        }
        catch (SqliteException exception)
        {
            LogWriter.Error("Odczyt kategorii nie powiódł się.", exception);
            return OperationResult<IReadOnlyList<Category>>.Fail(exception);
        }
    }

    /// <inheritdoc />
    protected override void BindInsert(SqliteCommand command, Category entity)
    {
        command.Parameters.AddWithValue("@name", entity.Name);
        command.Parameters.AddWithValue("@type", entity.Kind == CategoryKind.Income ? "income" : "expense");
        command.Parameters.AddWithValue("@parent_id", entity.ParentId.HasValue ? entity.ParentId.Value : DBNull.Value);
        command.Parameters.AddWithValue("@color", entity.Color ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@is_archived", entity.IsArchived ? 1 : 0);
    }

    /// <inheritdoc />
    protected override void BindUpdate(SqliteCommand command, Category entity)
    {
        BindInsert(command, entity);
        command.Parameters.AddWithValue("@id", entity.Id);
    }

    /// <inheritdoc />
    protected override Category MapRow(SqliteDataReader reader)
    {
        var name = reader.GetText("name");
        var parentId = reader.GetNullableInt32("parent_id");
        var color = reader.GetNullableText("color");
        var kind = reader.GetText("type") == "income" ? CategoryKind.Income : CategoryKind.Expense;

        Category category = kind == CategoryKind.Income
            ? new IncomeCategory(name, parentId, color)
            : new ExpenseCategory(name, parentId, color);

        category.Id = reader.GetInt32("id");
        category.IsArchived = reader.GetInt32("is_archived") != 0;
        return category;
    }

    /// <inheritdoc />
    protected override void SetId(Category entity, int id) => entity.Id = id;

    /// <inheritdoc />
    protected override int GetId(Category entity) => entity.Id;
}
