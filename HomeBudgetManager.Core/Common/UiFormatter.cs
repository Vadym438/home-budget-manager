using System.Globalization;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.Core.Common;

/// <summary>
/// Formatowanie wartości prezentowanych użytkownikowi: kwoty, daty i procenty
/// w polskiej konwencji. Klasa nie zależy od interfejsu graficznego,
/// dzięki czemu może być testowana niezależnie od aplikacji okienkowej.
/// </summary>
public static class UiFormatter
{
    private static readonly CultureInfo Polish = new("pl-PL");

    /// <summary>Znak waluty używany w interfejsie.</summary>
    public const string Currency = "zł";

    /// <summary>Formatuje kwotę, np. <c>1 234,50 zł</c>.</summary>
    public static string FormatMoney(Money amount)
    {
        ArgumentNullException.ThrowIfNull(amount);
        return $"{amount.Value.ToString("N2", Polish)} {Currency}";
    }

    /// <summary>
    /// Formatuje kwotę ze znakiem — kwota dodatnia dostaje znak plus,
    /// co ułatwia czytanie kolumny przychodów i wydatków.
    /// </summary>
    public static string FormatMoneySigned(Money amount)
    {
        ArgumentNullException.ThrowIfNull(amount);

        if (amount.Value > 0m)
        {
            return $"+{amount.Value.ToString("N2", Polish)} {Currency}";
        }

        if (amount.Value < 0m)
        {
            return $"-{Math.Abs(amount.Value).ToString("N2", Polish)} {Currency}";
        }

        return $"0,00 {Currency}";
    }

    /// <summary>Formatuje datę, np. <c>10.03.2026</c>.</summary>
    public static string FormatDate(DateTime date) => date.ToString("dd.MM.yyyy", Polish);

    /// <summary>Formatuje datę wraz z godziną, np. <c>10.03.2026 18:30</c>.</summary>
    public static string FormatDateTime(DateTime date) => date.ToString("dd.MM.yyyy HH:mm", Polish);

    /// <summary>Formatuje procent, np. <c>42,5 %</c>.</summary>
    public static string FormatPercent(decimal value) => $"{value.ToString("0.##", Polish)} %";

    /// <summary>Formatuje procent z jednym miejscem po przecinku.</summary>
    public static string FormatPercentPrecise(decimal value) => $"{value.ToString("0.0", Polish)} %";

    /// <summary>
    /// Odczytuje kwotę wpisaną przez użytkownika. Akceptuje zapis
    /// polski (<c>1 234,50</c>), angielski (<c>1,234.50</c>) oraz brak
    /// separatora tysięcy.
    /// </summary>
    public static bool TryParseAmount(string? text, out decimal amount)
    {
        amount = 0m;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        var normalized = text
            .Replace(" ", string.Empty)
            .Replace(" ", string.Empty)
            .Replace(" ", string.Empty)
            .Replace(",", ".")
            .Trim();

        return decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out amount);
    }

    /// <summary>
    /// Odczytuje kwotę zapisaną w polskiej konwencji i zwraca ją jako
    /// <see cref="Models.Money"/>. Kwota ujemna jest dopuszczalna.
    /// </summary>
    public static bool TryParseMoney(string? text, out Money amount)
    {
        amount = Money.Zero;
        if (!TryParseAmount(text, out var value))
        {
            return false;
        }

        amount = Money.Of(value);
        return true;
    }

    /// <summary>Zwraca nazwę rodzaju transakcji po polsku.</summary>
    public static string FormatTransactionKind(TransactionKind kind) => kind switch
    {
        TransactionKind.Income => "Przychód",
        TransactionKind.Expense => "Wydatek",
        _ => "Operacja"
    };

    /// <summary>Zwraca nazwę rodzaju portfela po polsku.</summary>
    public static string FormatWalletType(WalletType type) => type switch
    {
        WalletType.Cash => "Gotówka",
        WalletType.BankCard => "Karta płatnicza",
        WalletType.BankAccount => "Rachunek bankowy",
        WalletType.Savings => "Skarbonka",
        WalletType.Credit => "Kredyt",
        _ => "Portfel"
    };

    /// <summary>Zwraca nazwę rodzaju kategorii po polsku.</summary>
    public static string FormatCategoryKind(CategoryKind kind) => kind switch
    {
        CategoryKind.Income => "Przychody",
        CategoryKind.Expense => "Wydatki",
        _ => "Kategorie"
    };
}
