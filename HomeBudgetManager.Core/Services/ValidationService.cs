using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.Core.Services;

/// <summary>
/// Usługa walidacji danych wprowadzanych przez użytkownika.
/// Nie wykonuje zapytań do bazy — sprawdza wyłącznie poprawność wartości.
/// </summary>
public sealed class ValidationService
{
    /// <summary>
    /// Sprawdza kwotę operacji.
    /// </summary>
    /// <param name="value">Kwota do sprawdzenia.</param>
    /// <param name="allowZero">
    /// Gdy <c>true</c>, kwota zerowa jest dopuszczalna (np. limit kategorii).
    /// </param>
    public OperationResult<Money> ValidateAmount(decimal? value, bool allowZero = false)
    {
        if (!value.HasValue)
        {
            return OperationResult<Money>.Fail("Kwota jest wymagana.");
        }

        if (value.Value < 0m)
        {
            return OperationResult<Money>.Fail("Kwota nie może być ujemna.");
        }

        if (value.Value == 0m && !allowZero)
        {
            return OperationResult<Money>.Fail("Kwota musi być większa od zera.");
        }

        return OperationResult<Money>.Ok(Money.Of(value.Value));
    }

    /// <summary>Sprawdza, czy wybrano kategorię.</summary>
    public OperationResult<int> ValidateCategoryId(int? categoryId)
    {
        if (!categoryId.HasValue || categoryId.Value <= 0)
        {
            return OperationResult<int>.Fail("Należy wybrać kategorię.");
        }

        return OperationResult<int>.Ok(categoryId.Value);
    }

    /// <summary>
    /// Sprawdza datę operacji.
    /// </summary>
    /// <param name="value">Data do sprawdzenia.</param>
    /// <param name="allowFuture">
    /// Gdy <c>true</c>, data w przyszłości jest dopuszczalna
    /// (np. planowana płatność cykliczna).
    /// </param>
    public OperationResult<DateTime> ValidateDate(DateTime? value, bool allowFuture = false)
    {
        if (!value.HasValue)
        {
            return OperationResult<DateTime>.Fail("Data jest wymagana.");
        }

        var date = value.Value.Date;
        if (!allowFuture && date > DateTime.Today)
        {
            return OperationResult<DateTime>.Fail("Data nie może być w przyszłości.");
        }

        return OperationResult<DateTime>.Ok(date);
    }

    /// <summary>Sprawdza tekst w polu opisu lub notatki.</summary>
    /// <param name="value">Tekst do sprawdzenia.</param>
    /// <param name="required">Gdy <c>true</c>, pole nie może być puste.</param>
    /// <param name="maxLength">Maksymalna dopuszczalna długość tekstu.</param>
    public OperationResult<string> ValidateText(string? value, bool required, int maxLength = 200)
    {
        var text = (value ?? string.Empty).Trim();

        if (required && text.Length == 0)
        {
            return OperationResult<string>.Fail("Pole jest wymagane.");
        }

        if (text.Length > maxLength)
        {
            return OperationResult<string>.Fail($"Tekst może mieć najwyżej {maxLength} znaków.");
        }

        return OperationResult<string>.Ok(text);
    }
}
