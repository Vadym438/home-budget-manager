using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.Tests.Common;

/// <summary>
/// Testy formatowania wartości prezentowanych użytkownikowi.
/// </summary>
public class UiFormatterTests
{
    [Fact]
    public void Kwota_jest_formatowana_w_polskiej_konwencji()
    {
        var text = UiFormatter.FormatMoney(Money.Of(1234.5m));

        Assert.Contains("1", text);
        Assert.Contains("234,50", text);
        Assert.EndsWith("zł", text);
    }

    [Fact]
    public void Kwota_ujemna_jest_formatowana_ze_znakiem_minus()
    {
        var text = UiFormatter.FormatMoney(Money.Of(-50m));

        Assert.Contains("-50,00", text);
    }

    [Fact]
    public void Kwota_ze_znakiem_dodaje_plus_dla_dodatniej()
    {
        Assert.StartsWith("+", UiFormatter.FormatMoneySigned(Money.Of(10m)));
        Assert.StartsWith("-", UiFormatter.FormatMoneySigned(Money.Of(-10m)));
        Assert.DoesNotContain("+", UiFormatter.FormatMoneySigned(Money.Zero));
    }

    [Fact]
    public void Data_jest_formatowana_w_zapisie_polskim()
    {
        Assert.Equal("10.03.2026", UiFormatter.FormatDate(new DateTime(2026, 3, 10)));
    }

    [Fact]
    public void Data_z_godzina_jest_formatowana_z_godzina()
    {
        Assert.Equal("10.03.2026 18:30", UiFormatter.FormatDateTime(new DateTime(2026, 3, 10, 18, 30, 0)));
    }

    [Fact]
    public void Procent_jest_formatowany_bez_miejsc_po_przecinku_gdy_nie_trzeba()
    {
        Assert.Equal("42 %", UiFormatter.FormatPercent(42m));
        Assert.Equal("42,5 %", UiFormatter.FormatPercent(42.5m));
        Assert.Equal("42,5 %", UiFormatter.FormatPercentPrecise(42.46m));
    }

    [Fact]
    public void Kwota_wpisana_po_polsku_jest_odczytywana()
    {
        Assert.True(UiFormatter.TryParseAmount("1234,50", out var amount));
        Assert.Equal(1234.50m, amount);
    }

    [Fact]
    public void Kwota_bez_separatora_tysiecy_jest_odczytywana()
    {
        Assert.True(UiFormatter.TryParseAmount("1234.50", out var amount));
        Assert.Equal(1234.50m, amount);
    }

    [Fact]
    public void Kwota_ujemna_jest_odczytywana()
    {
        Assert.True(UiFormatter.TryParseAmount("-50,25", out var amount));
        Assert.Equal(-50.25m, amount);
    }

    [Fact]
    public void Pusty_tekst_nie_jest_kwota()
    {
        Assert.False(UiFormatter.TryParseAmount("   ", out _));
        Assert.False(UiFormatter.TryParseAmount(null, out _));
        Assert.False(UiFormatter.TryParseAmount("abc", out _));
    }

    [Fact]
    public void Odczytana_kwota_tworzy_typ_money()
    {
        Assert.True(UiFormatter.TryParseMoney("99,99", out var amount));
        Assert.Equal(99.99m, amount.Value);
    }

    [Fact]
    public void Nazwy_rodzajow_sa_po_polsku()
    {
        Assert.Equal("Przychód", UiFormatter.FormatTransactionKind(TransactionKind.Income));
        Assert.Equal("Wydatek", UiFormatter.FormatTransactionKind(TransactionKind.Expense));
        Assert.Equal("Gotówka", UiFormatter.FormatWalletType(WalletType.Cash));
        Assert.Equal("Kredyt", UiFormatter.FormatWalletType(WalletType.Credit));
        Assert.Equal("Wydatki", UiFormatter.FormatCategoryKind(CategoryKind.Expense));
    }
}
