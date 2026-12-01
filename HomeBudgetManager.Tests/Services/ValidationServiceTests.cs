using HomeBudgetManager.Core.Services;

namespace HomeBudgetManager.Tests.Services;

/// <summary>
/// Testy walidacji danych wprowadzanych przez użytkownika.
/// </summary>
public class ValidationServiceTests
{
    private readonly ValidationService _validation = new();

    [Fact]
    public void Kwota_dodatnia_jest_prawidlowa()
    {
        var result = _validation.ValidateAmount(49.99m);

        Assert.True(result.Success);
        Assert.Equal(49.99m, result.Value!.Value);
    }

    [Fact]
    public void Brak_kwoty_kończy_sie_błędem()
    {
        var result = _validation.ValidateAmount(null);

        Assert.False(result.Success);
        Assert.Contains("wymagana", result.ErrorMessage);
    }

    [Fact]
    public void Kwota_ujemna_jest_błędem()
    {
        var result = _validation.ValidateAmount(-10m);

        Assert.False(result.Success);
        Assert.Contains("ujemna", result.ErrorMessage);
    }

    [Fact]
    public void Kwota_zero_jest_błędem_gdy_nie_zezwolono_na_zero()
    {
        var result = _validation.ValidateAmount(0m);

        Assert.False(result.Success);
        Assert.Contains("większa od zera", result.ErrorMessage);
    }

    [Fact]
    public void Kwota_zero_jest_dozwolona_gdy_zezwolono_na_zero()
    {
        var result = _validation.ValidateAmount(0m, allowZero: true);

        Assert.True(result.Success);
        Assert.True(result.Value!.IsZero);
    }

    [Fact]
    public void Kategoria_musi_byc_wybrana()
    {
        Assert.False(_validation.ValidateCategoryId(null).Success);
        Assert.False(_validation.ValidateCategoryId(0).Success);
        Assert.False(_validation.ValidateCategoryId(-3).Success);
    }

    [Fact]
    public void Poprawna_kategoria_jest_akceptowana()
    {
        var result = _validation.ValidateCategoryId(7);

        Assert.True(result.Success);
        Assert.Equal(7, result.Value);
    }

    [Fact]
    public void Data_w_przyszlosci_jest_bledem()
    {
        var result = _validation.ValidateDate(DateTime.Today.AddDays(1));

        Assert.False(result.Success);
        Assert.Contains("przyszłości", result.ErrorMessage);
    }

    [Fact]
    public void Data_w_przyszlosci_jest_dozwolona_gdy_zezwolono_na_przyszle_daty()
    {
        var tomorrow = DateTime.Today.AddDays(1);
        var result = _validation.ValidateDate(tomorrow, allowFuture: true);

        Assert.True(result.Success);
        Assert.Equal(tomorrow, result.Value);
    }

    [Fact]
    public void Data_jest_obcinana_do_doby()
    {
        var result = _validation.ValidateDate(DateTime.Today.AddHours(15));

        Assert.True(result.Success);
        Assert.Equal(DateTime.Today, result.Value);
    }

    [Fact]
    public void Brak_daty_kończy_sie_błędem()
    {
        var result = _validation.ValidateDate(null);

        Assert.False(result.Success);
        Assert.Contains("wymagana", result.ErrorMessage);
    }

    [Fact]
    public void Wymagany_tekst_nie_moze_byc_pusty()
    {
        var result = _validation.ValidateText("   ", required: true);

        Assert.False(result.Success);
        Assert.Contains("wymagane", result.ErrorMessage);
    }

    [Fact]
    public void Opcjonalny_tekst_moze_byc_pusty()
    {
        var result = _validation.ValidateText(null, required: false);

        Assert.True(result.Success);
        Assert.Equal(string.Empty, result.Value);
    }

    [Fact]
    public void Tekst_jest_przycinany_z_krańcow()
    {
        var result = _validation.ValidateText("  zakupy  ", required: false);

        Assert.True(result.Success);
        Assert.Equal("zakupy", result.Value);
    }

    [Fact]
    public void Za_dlugi_tekst_jest_błędem()
    {
        var result = _validation.ValidateText(new string('x', 11), required: false, maxLength: 10);

        Assert.False(result.Success);
        Assert.Contains("10 znaków", result.ErrorMessage);
    }
}
