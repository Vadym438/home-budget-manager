using HomeBudgetManager.Core.Models;
using HomeBudgetManager.Tests.Data;

namespace HomeBudgetManager.Tests.Services;

/// <summary>
/// Testy usługi operacji finansowych: walidacja danych wejściowych
/// oraz zapis przychodów i wydatków.
/// </summary>
public class TransactionServiceTests
{
    [Fact]
    public void Dodany_wydatek_zapisuje_sie_w_bazie()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var categoryId = context.Categories.GetByKind(CategoryKind.Expense).Value!.First().Id;

        var result = context.TransactionsService.Add(
            TransactionKind.Expense,
            49.99m,
            categoryId,
            new DateTime(2026, 3, 10),
            "Zakupy");

        Assert.True(result.Success);
        Assert.True(result.Value!.Id > 0);
        Assert.Equal(TransactionKind.Expense, result.Value.Kind);
        Assert.Equal(49.99m, result.Value.Amount.Value);
        Assert.Equal("Zakupy", result.Value.Description);
    }

    [Fact]
    public void Dodany_przychod_zapisuje_sie_w_bazie()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var categoryId = context.Categories.GetByKind(CategoryKind.Income).Value!.First().Id;

        var result = context.TransactionsService.Add(
            TransactionKind.Income,
            3000m,
            categoryId,
            new DateTime(2026, 3, 10),
            "Wynagrodzenie");

        Assert.True(result.Success);
        Assert.Equal(TransactionKind.Income, result.Value!.Kind);
        Assert.Equal(1, result.Value.Sign);
    }

    [Fact]
    public void Kwota_zero_jest_bledem()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var categoryId = context.Categories.GetByKind(CategoryKind.Expense).Value!.First().Id;

        var result = context.TransactionsService.Add(
            TransactionKind.Expense,
            0m,
            categoryId,
            new DateTime(2026, 3, 10));

        Assert.False(result.Success);
        Assert.Contains("większa od zera", result.ErrorMessage);
    }

    [Fact]
    public void Kwota_ujemna_jest_bledem()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var categoryId = context.Categories.GetByKind(CategoryKind.Expense).Value!.First().Id;

        var result = context.TransactionsService.Add(
            TransactionKind.Expense,
            -20m,
            categoryId,
            new DateTime(2026, 3, 10));

        Assert.False(result.Success);
        Assert.Contains("ujemna", result.ErrorMessage);
    }

    [Fact]
    public void Brak_kategorii_jest_bledem()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);

        var result = context.TransactionsService.Add(
            TransactionKind.Expense,
            10m,
            0,
            new DateTime(2026, 3, 10));

        Assert.False(result.Success);
        Assert.Contains("kategori", result.ErrorMessage);
    }

    [Fact]
    public void Data_w_przyszlosci_jest_bledem()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var categoryId = context.Categories.GetByKind(CategoryKind.Expense).Value!.First().Id;

        var result = context.TransactionsService.Add(
            TransactionKind.Expense,
            10m,
            categoryId,
            DateTime.Today.AddDays(1));

        Assert.False(result.Success);
        Assert.Contains("przyszłości", result.ErrorMessage);
    }

    [Fact]
    public void Operacje_odczytywane_sa_po_okresie()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var categoryId = context.Categories.GetByKind(CategoryKind.Expense).Value!.First().Id;

        context.TransactionsService.Add(TransactionKind.Expense, 10m, categoryId, new DateTime(2026, 3, 5));
        context.TransactionsService.Add(TransactionKind.Expense, 20m, categoryId, new DateTime(2026, 4, 5));

        var result = context.TransactionsService.GetByPeriod(Period.ForMonth(2026, 3));

        Assert.True(result.Success);
        Assert.Single(result.Value!);
        Assert.Equal(10m, result.Value![0].Amount.Value);
    }

    [Fact]
    public void Usuniecie_operacji_zwraca_sukces()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var categoryId = context.Categories.GetByKind(CategoryKind.Expense).Value!.First().Id;

        var added = context.TransactionsService.Add(
            TransactionKind.Expense,
            10m,
            categoryId,
            new DateTime(2026, 3, 5));

        var result = context.TransactionsService.Delete(added.Value!.Id);

        Assert.True(result.Success);
        Assert.True(result.Value);
    }
}
