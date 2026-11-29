using System.Globalization;
using Microsoft.Data.Sqlite;

namespace HomeBudgetManager.Core.Data;

/// <summary>
/// Pomocnicze metody odczytu kolumn z <see cref="SqliteDataReader"/>.
/// Zabezpieczają przed brakiem wartości (NULL) i jednolitym sposobem konwersji typów.
/// </summary>
public static class SqliteRowMapper
{
    /// <summary>Odczytuje liczbę całkowitą.</summary>
    public static int GetInt32(this SqliteDataReader reader, string column)
        => reader.GetInt32(reader.GetOrdinal(column));

    /// <summary>Odczytuje opcjonalną liczbę całkowitą.</summary>
    public static int? GetNullableInt32(this SqliteDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetInt32(ordinal);
    }

    /// <summary>Odczytuje kwotę jako <see cref="decimal"/>.</summary>
    public static decimal GetDecimal(this SqliteDataReader reader, string column)
        => Convert.ToDecimal(reader.GetValue(reader.GetOrdinal(column)), CultureInfo.InvariantCulture);

    /// <summary>Odczytuje opcjonalną kwotę.</summary>
    public static decimal? GetNullableDecimal(this SqliteDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : Convert.ToDecimal(reader.GetValue(ordinal), CultureInfo.InvariantCulture);
    }

    /// <summary>Odczytuje datę zapisaną w formacie ISO-8601.</summary>
    public static DateTime GetDate(this SqliteDataReader reader, string column)
    {
        var value = reader.GetValue(reader.GetOrdinal(column));
        return value is string text
            ? DateTime.Parse(text, CultureInfo.InvariantCulture, DateTimeStyles.None)
            : Convert.ToDateTime(value, CultureInfo.InvariantCulture);
    }

    /// <summary>Odczytuje opcjonalną datę.</summary>
    public static DateTime? GetNullableDate(this SqliteDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        if (reader.IsDBNull(ordinal))
        {
            return null;
        }

        var value = reader.GetValue(ordinal);
        return value is string text
            ? DateTime.Parse(text, CultureInfo.InvariantCulture, DateTimeStyles.None)
            : Convert.ToDateTime(value, CultureInfo.InvariantCulture);
    }

    /// <summary>Odczytuje tekst (w razie NULL zwraca pusty ciąg).</summary>
    public static string GetText(this SqliteDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? string.Empty : reader.GetString(ordinal);
    }

    /// <summary>Odczytuje opcjonalny tekst.</summary>
    public static string? GetNullableText(this SqliteDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
    }
}
