using HomeBudgetManager.Core.Common;
using Microsoft.Data.Sqlite;

namespace HomeBudgetManager.Core.Data;

/// <summary>
/// Uogólniony kontrakt dostępu do danych (CRUD).
/// Klasa abstrakcyjna — implementuje wspólną obsługę zapytań, a klasy pochodne
/// dostarczają wyłącznie mapowanie encji na wiersze bazy i odwrotnie.
/// </summary>
/// <typeparam name="T">Typ encji przechowywanej w repozytorium.</typeparam>
public abstract class Repository<T> where T : class
{
    /// <summary>Tworzy repozytorium dla podanej bazy danych.</summary>
    protected Repository(SqliteDatabase database)
    {
        ArgumentNullException.ThrowIfNull(database);
        Database = database;
    }

    /// <summary>Baza danych używana przez repozytorium.</summary>
    protected SqliteDatabase Database { get; }

    /// <summary>Nazwa tabeli, z której korzysta repozytorium.</summary>
    protected abstract string TableName { get; }

    /// <summary>Zapytanie <c>INSERT</c> z parametrami o nazwach <c>@p0</c>, <c>@p1</c>, …</summary>
    protected abstract string InsertSql { get; }

    /// <summary>Zapytanie <c>UPDATE</c> z parametrami o nazwach <c>@p0</c>, <c>@p1</c>, …</summary>
    protected abstract string UpdateSql { get; }

    /// <summary>Wiąże parametry zapytania <c>INSERT</c> z danymi encji.</summary>
    protected abstract void BindInsert(SqliteCommand command, T entity);

    /// <summary>Wiąże parametry zapytania <c>UPDATE</c> z danymi encji.</summary>
    protected abstract void BindUpdate(SqliteCommand command, T entity);

    /// <summary>Buduje encję z wiersza wyniku zapytania.</summary>
    protected abstract T MapRow(SqliteDataReader reader);

    /// <summary>Ustawia identyfikator zapisanej encji.</summary>
    protected abstract void SetId(T entity, int id);

    /// <summary>Odczytuje wszystkie rekordy z tabeli.</summary>
    public virtual OperationResult<IReadOnlyList<T>> GetAll()
    {
        try
        {
            using var connection = Database.OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = $"SELECT * FROM {TableName} ORDER BY id;";

            var items = new List<T>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                items.Add(MapRow(reader));
            }

            return OperationResult<IReadOnlyList<T>>.Ok(items);
        }
        catch (SqliteException exception)
        {
            LogWriter.Error($"Odczyt tabeli {TableName} nie powiódł się.", exception);
            return OperationResult<IReadOnlyList<T>>.Fail(exception);
        }
    }

    /// <summary>Odczytuje pojedynczy rekord po identyfikatorze.</summary>
    public virtual OperationResult<T?> GetById(int id)
    {
        try
        {
            using var connection = Database.OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = $"SELECT * FROM {TableName} WHERE id = @id;";
            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();
            return reader.Read()
                ? OperationResult<T?>.Ok(MapRow(reader))
                : OperationResult<T?>.Fail($"Nie znaleziono rekordu o identyfikatorze {id}.");
        }
        catch (SqliteException exception)
        {
            LogWriter.Error($"Odczyt rekordu z tabeli {TableName} nie powiódł się.", exception);
            return OperationResult<T?>.Fail(exception);
        }
    }

    /// <summary>Dodaje nowy rekord i uzupełnia jego identyfikator.</summary>
    public virtual OperationResult<T> Insert(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        try
        {
            using var connection = Database.OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = InsertSql;
            BindInsert(command, entity);
            command.ExecuteNonQuery();

            SetId(entity, (int)Database.GetLastInsertRowId(connection));
            return OperationResult<T>.Ok(entity);
        }
        catch (SqliteException exception)
        {
            LogWriter.Error($"Dodanie rekordu do tabeli {TableName} nie powiodło się.", exception);
            return OperationResult<T>.Fail(exception);
        }
    }

    /// <summary>Aktualizuje istniejący rekord.</summary>
    public virtual OperationResult<T> Update(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        try
        {
            using var connection = Database.OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = UpdateSql;
            BindUpdate(command, entity);

            var affected = command.ExecuteNonQuery();
            return affected == 0
                ? OperationResult<T>.Fail($"Nie znaleziono rekordu o identyfikatorze {GetId(entity)}.")
                : OperationResult<T>.Ok(entity);
        }
        catch (SqliteException exception)
        {
            LogWriter.Error($"Aktualizacja rekordu w tabeli {TableName} nie powiodła się.", exception);
            return OperationResult<T>.Fail(exception);
        }
    }

    /// <summary>Usuwa rekord po identyfikatorze.</summary>
    public virtual OperationResult<bool> Delete(int id)
    {
        try
        {
            using var connection = Database.OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = $"DELETE FROM {TableName} WHERE id = @id;";
            command.Parameters.AddWithValue("@id", id);

            var affected = command.ExecuteNonQuery();
            return OperationResult<bool>.Ok(affected > 0);
        }
        catch (SqliteException exception)
        {
            LogWriter.Error($"Usunięcie rekordu z tabeli {TableName} nie powiodło się.", exception);
            return OperationResult<bool>.Fail(exception);
        }
    }

    /// <summary>Odczytuje identyfikator encji (używany w komunikatach błędów).</summary>
    protected abstract int GetId(T entity);
}
