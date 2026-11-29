using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.Tests.Models;

/// <summary>
/// Testy przedziału czasowego <see cref="Period"/> — budowanie miesięcy i zawieranie dat.
/// </summary>
public class PeriodTests
{
    [Fact]
    public void ForMonth_zwraca_caly_miesiac()
    {
        var period = Period.ForMonth(2026, 2);

        Assert.Equal(new DateTime(2026, 2, 1), period.From);
        Assert.Equal(new DateTime(2026, 2, 28), period.To);
        Assert.Equal(28, period.DaysCount);
    }

    [Fact]
    public void ForMonth_uwzglednia_lut_w_roku_przestepnym()
    {
        var period = Period.ForMonth(2024, 2);

        Assert.Equal(new DateTime(2024, 2, 29), period.To);
        Assert.Equal(29, period.DaysCount);
    }

    [Fact]
    public void Klucz_miesiac_ma_format_rrrr_mm()
    {
        Assert.Equal("2026-02", Period.ForMonth(2026, 2).MonthKey);
        Assert.Equal("2026-11", Period.ForMonth(2026, 11).MonthKey);
    }

    [Fact]
    public void ForMonth_z_klucza_jest_rowny_wersji_z_liczb()
    {
        var zLiczbami = Period.ForMonth(2025, 7);
        var zKluczem = Period.ForMonth("2025-07");

        Assert.Equal(zLiczbami.From, zKluczem.From);
        Assert.Equal(zLiczbami.To, zKluczem.To);
    }

    [Fact]
    public void ForMonth_odrzuca_pusty_klucz()
    {
        Assert.Throws<ArgumentException>(() => Period.ForMonth("  "));
    }

    [Fact]
    public void ForMonth_odrzuca_klucz_w_niepoprawnym_formacie()
    {
        Assert.Throws<FormatException>(() => Period.ForMonth("2026-13-01"));
        Assert.Throws<FormatException>(() => Period.ForMonth("lipiec"));
    }

    [Fact]
    public void ForMonth_odrzuca_nieprawidlowy_miesiac()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Period.ForMonth(2026, 13));
        Assert.Throws<ArgumentOutOfRangeException>(() => Period.ForMonth(2026, 0));
    }

    [Fact]
    public void ForMonth_odrzuca_nieprawidlowy_rok()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Period.ForMonth(0, 5));
    }

    [Fact]
    public void Konstruktor_odrzuca_przedzial_odwrocony()
    {
        Assert.Throws<ArgumentException>(() => new Period(new DateTime(2026, 5, 10), new DateTime(2026, 5, 9)));
    }

    [Fact]
    public void Konstruktor_akceptuje_jednodniowy_przedzial()
    {
        var day = new DateTime(2026, 5, 10);
        var period = new Period(day, day);

        Assert.Equal(1, period.DaysCount);
    }

    [Fact]
    public void Konstruktor_obcina_godziny_do_daty()
    {
        var period = new Period(new DateTime(2026, 5, 10, 8, 30, 0), new DateTime(2026, 5, 12, 23, 59, 59));

        Assert.Equal(new DateTime(2026, 5, 10), period.From);
        Assert.Equal(new DateTime(2026, 5, 12), period.To);
    }

    [Fact]
    public void Contains_obejmuje_oba_krańce_przedzialu()
    {
        var period = Period.ForMonth(2026, 2);

        Assert.True(period.Contains(new DateTime(2026, 2, 1)));
        Assert.True(period.Contains(new DateTime(2026, 2, 15)));
        Assert.True(period.Contains(new DateTime(2026, 2, 28)));
    }

    [Fact]
    public void Contains_odrzuca_daty_poza_przedzialem()
    {
        var period = Period.ForMonth(2026, 2);

        Assert.False(period.Contains(new DateTime(2026, 1, 31)));
        Assert.False(period.Contains(new DateTime(2026, 3, 1)));
    }

    [Fact]
    public void Contains_ignoruje_godziny_w_dacie()
    {
        var period = Period.ForMonth(2026, 2);

        Assert.True(period.Contains(new DateTime(2026, 2, 10, 18, 45, 0)));
    }
}
