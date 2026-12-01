namespace HomeBudgetManager.Core.Common;

/// <summary>
/// Wynik operacji wykonanej na warstwie danych. Zamiast wyjątków warstwa UI otrzymuje
/// jednoznaczny opis sukcesu lub błędu wraz z kodem błędu SQLite.
/// </summary>
/// <typeparam name="T">Typ wartości zwracanej przez operację.</typeparam>
public sealed class OperationResult<T>
{
    private OperationResult(bool success, T? value, string? errorMessage, int? sqliteErrorCode)
    {
        Success = success;
        Value = value;
        ErrorMessage = errorMessage;
        SqliteErrorCode = sqliteErrorCode;
    }

    /// <summary>Czy operacja zakończyła się powodzeniem.</summary>
    public bool Success { get; }

    /// <summary>Wartość zwrócona przez operację (gdy <see cref="Success"/> jest prawdziwe).</summary>
    public T? Value { get; }

    /// <summary>Opis błędu (gdy <see cref="Success"/> jest fałszywe).</summary>
    public string? ErrorMessage { get; }

    /// <summary>Kod błędu SQLite (gdy dostępny).</summary>
    public int? SqliteErrorCode { get; }

    /// <summary>Tworzy wynik powodzenia.</summary>
    public static OperationResult<T> Ok(T value) => new(true, value, null, null);

    /// <summary>Tworzy wynik niepowodzenia z komunikatem.</summary>
    public static OperationResult<T> Fail(string errorMessage, int? sqliteErrorCode = null)
        => new(false, default, errorMessage, sqliteErrorCode);

    /// <summary>Tworzy wynik niepowodzenia na podstawie wyjątku.</summary>
    public static OperationResult<T> Fail(Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);
        var code = exception is Microsoft.Data.Sqlite.SqliteException sqlite ? sqlite.SqliteErrorCode : (int?)null;
        return new(false, default, exception.Message, code);
    }

    /// <summary>Informacja o błędzie gotowa do pokazania użytkownikowi.</summary>
    public string DescribeError() => SqliteErrorCode.HasValue
        ? $"{ErrorMessage} (kod SQLite: {SqliteErrorCode.Value})"
        : ErrorMessage ?? "Nieznany błąd.";

    /// <summary>
    /// Przenosi niepowodzenie na wynik innego typu, zachowując komunikat
    /// oraz kod błędu SQLite. Pozwala warstwom usług przekazywać błędy
    /// bez utraty szczegółów.
    /// </summary>
    /// <typeparam name="TTo">Typ wartości zwracanej przez operację docelową.</typeparam>
    public OperationResult<TTo> PropagateError<TTo>()
    {
        var message = ErrorMessage ?? "Nieznany błąd.";
        return SqliteErrorCode.HasValue
            ? OperationResult<TTo>.Fail(message, SqliteErrorCode.Value)
            : OperationResult<TTo>.Fail(message);
    }
}
