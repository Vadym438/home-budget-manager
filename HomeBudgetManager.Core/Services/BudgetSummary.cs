using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.Core.Services;

/// <summary>
/// Podsumowanie przychodów i wydatków za wskazany przedział czasowy.
/// </summary>
public sealed class BudgetSummary
{
    /// <summary>Suma przychodów w okresie.</summary>
    public Money Income { get; set; } = Money.Zero;

    /// <summary>Suma wydatków w okresie.</summary>
    public Money Expenses { get; set; } = Money.Zero;

    /// <summary>Saldo okresu (przychody minus wydatki).</summary>
    public Money Balance => Income.Minus(Expenses);

    /// <summary>Liczba operacji uwzględnionych w podsumowaniu.</summary>
    public int TransactionCount { get; set; }

    /// <inheritdoc />
    public override string ToString() => $"{Income} przychodów, {Expenses} wydatków, saldo {Balance}";
}
