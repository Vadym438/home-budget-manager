using HomeBudgetManager.Core.Models;
using HomeBudgetManager.Tests.Data;

namespace HomeBudgetManager.Tests.Services;

/// <summary>
/// Testy usługi słownika kategorii.
/// </summary>
public class CategoryServiceTests
{
    [Fact]
    public void Dodana_kategoria_zapisuje_sie_w_bazie()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);

        var result = context.CategoriesService.Add("Rower", CategoryKind.Expense, color: "#2DA44E");

        Assert.True(result.Success);
        Assert.True(result.Value!.Id > 0);
        Assert.Equal("Rower", result.Value.Name);
        Assert.Equal(CategoryKind.Expense, result.Value.Kind);
        Assert.IsType<ExpenseCategory>(result.Value);
    }

    [Fact]
    public void Kategoria_przychodow_jest_innego_typu()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);

        var result = context.CategoriesService.Add("Odsetki", CategoryKind.Income);

        Assert.True(result.Success);
        Assert.IsType<IncomeCategory>(result.Value);
        Assert.Equal(CategoryKind.Income, result.Value!.Kind);
    }

    [Fact]
    public void Pusta_nazwa_jest_bledem()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);

        var result = context.CategoriesService.Add("   ", CategoryKind.Expense);

        Assert.False(result.Success);
        Assert.Contains("wymagane", result.ErrorMessage);
    }

    [Fact]
    public void Powtorzona_nazwa_kończy_sie_błędem_sqlite()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);

        Assert.True(context.CategoriesService.Add("Rower", CategoryKind.Expense).Success);

        var result = context.CategoriesService.Add("Rower", CategoryKind.Expense);

        Assert.False(result.Success);
        Assert.True(result.SqliteErrorCode.HasValue);
    }

    [Fact]
    public void Podkategoria_odwołuje_sie_do_rodzica()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);

        var parent = context.CategoriesService.Add("Gospodarka", CategoryKind.Expense).Value!;
        var child = context.CategoriesService.Add("Samochód", CategoryKind.Expense, parent.Id);

        Assert.True(child.Success);
        Assert.Equal(parent.Id, child.Value!.ParentId);
    }

    [Fact]
    public void Archiwizacja_oznacza_kategorie_jako_zarchiwizowana()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);

        var category = context.CategoriesService.Add("Rower", CategoryKind.Expense).Value!;

        var result = context.CategoriesService.SetArchived(category.Id, true);

        Assert.True(result.Success);
        Assert.True(result.Value!.IsArchived);
        Assert.True(context.Categories.GetById(category.Id).Value!.IsArchived);
    }

    [Fact]
    public void Usunięcie_kategorii_zwraca_sukces()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);

        var category = context.CategoriesService.Add("Rower", CategoryKind.Expense).Value!;

        var result = context.CategoriesService.Delete(category.Id);

        Assert.True(result.Success);
        Assert.True(result.Value);
    }
}
