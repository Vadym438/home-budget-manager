using HomeBudgetManager.Core.Data;
using HomeBudgetManager.Core.Models;
using HomeBudgetManager.Tests.Data;

namespace HomeBudgetManager.Tests.Data;

/// <summary>
/// Testy repozytorium cyklicznych płatności.
/// </summary>
public class RecurringPaymentRepositoryTests
{
    [Fact]
    public void Platnosc_cykliczna_zapisuje_sie_i_odczytuje()
    {
        using var database = new TestDatabase();
        var repository = new RecurringPaymentRepository(database.Database);
        var categoryId = new CategoryRepository(database.Database).GetByKind(CategoryKind.Expense).Value!.First().Id;

        var payment = new RecurringPayment(
            "Czynsz",
            Money.Of(1500m),
            categoryId,
            1,
            new DateTime(2026, 1, 1),
            description: "Czynsz najmu");

        var insertResult = repository.Insert(payment);

        Assert.True(insertResult.Success);
        Assert.True(payment.Id > 0);

        var readResult = repository.GetById(payment.Id);
        Assert.True(readResult.Success);
        Assert.Equal("Czynsz", readResult.Value!.Name);
        Assert.Equal(1500m, readResult.Value.Amount.Value);
        Assert.Equal(1, readResult.Value.DayOfMonth);
        Assert.Equal(new DateTime(2026, 1, 1), readResult.Value.StartDate);
        Assert.Equal("Czynsz najmu", readResult.Value.Description);
        Assert.True(readResult.Value.IsActive);
    }

    [Fact]
    public void Nieaktywne_platnosci_sa_odczytywane_separatnie()
    {
        using var database = new TestDatabase();
        var repository = new RecurringPaymentRepository(database.Database);
        var categoryId = new CategoryRepository(database.Database).GetByKind(CategoryKind.Expense).Value!.First().Id;

        var active = new RecurringPayment("Czynsz", Money.Of(1500m), categoryId, 1, new DateTime(2026, 1, 1));
        var inactive = new RecurringPayment("Internet", Money.Of(80m), categoryId, 10, new DateTime(2026, 1, 1))
        {
            IsActive = false
        };

        Assert.True(repository.Insert(active).Success);
        Assert.True(repository.Insert(inactive).Success);

        var result = repository.GetActive();

        Assert.True(result.Success);
        Assert.Equal("Czynsz", Assert.Single(result.Value!).Name);
    }

    [Fact]
    public void Aktualizacja_platnosci_zmienia_dzien_miesiaca()
    {
        using var database = new TestDatabase();
        var repository = new RecurringPaymentRepository(database.Database);
        var categoryId = new CategoryRepository(database.Database).GetByKind(CategoryKind.Expense).Value!.First().Id;

        var payment = new RecurringPayment("Czynsz", Money.Of(1500m), categoryId, 1, new DateTime(2026, 1, 1));
        Assert.True(repository.Insert(payment).Success);

        payment.DayOfMonth = 5;
        payment.Amount = Money.Of(1600m);
        var updateResult = repository.Update(payment);

        Assert.True(updateResult.Success);

        var readResult = repository.GetById(payment.Id);
        Assert.Equal(5, readResult.Value!.DayOfMonth);
        Assert.Equal(1600m, readResult.Value.Amount.Value);
    }

    [Fact]
    public void Dzien_miesiaca_poza_zakresem_jest_bledem()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new RecurringPayment(
            "Czynsz",
            Money.Of(1500m),
            1,
            32,
            new DateTime(2026, 1, 1)));
    }
}
