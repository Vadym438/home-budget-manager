using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.WinForms.Forms;

/// <summary>
/// Widok słownika kategorii: dodawanie, edycja, archiwizacja i usuwanie.
/// </summary>
public partial class CategoryView : UserControl
{
    private const int NoParent = -1;

    private readonly AppServices _services;
    private readonly List<Category> _categories = new();
    private int? _editedCategoryId;

    /// <summary>Tworzy widok słownika kategorii.</summary>
    public CategoryView(AppServices services)
    {
        ArgumentNullException.ThrowIfNull(services);

        _services = services;
        InitializeComponent();

        BuildColumns();
        FillKindCombo();
    }

    /// <inheritdoc />
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        RefreshData();
    }

    /// <summary>Tworzy kolumny tabeli kategorii.</summary>
    private void BuildColumns()
    {
        grid.Columns.Add("name", "Nazwa");
        grid.Columns.Add("kind", "Rodzaj");
        grid.Columns.Add("parent", "Kategoria nadrzędna");
        grid.Columns.Add("archived", "Zarchiwizowana");

        grid.Columns[0].Width = 220;
        grid.Columns[1].Width = 120;
        grid.Columns[2].Width = 200;
        grid.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
    }

    /// <summary>Wczytuje rodzaje kategorii do listy wyboru.</summary>
    private void FillKindCombo()
    {
        cmbKind.Items.Clear();
        cmbKind.Items.Add(new KindOption(CategoryKind.Expense, "Wydatki"));
        cmbKind.Items.Add(new KindOption(CategoryKind.Income, "Przychody"));
        cmbKind.SelectedIndex = 0;
    }

    /// <summary>Odświeża listę kategorii oraz listę kategorii nadrzędnych.</summary>
    public void RefreshData()
    {
        var categories = _services.CategoriesService.GetAll();
        if (!categories.Success)
        {
            grid.Rows.Clear();
            return;
        }

        _categories.Clear();
        _categories.AddRange(categories.Value!);

        grid.Rows.Clear();
        foreach (var category in _categories)
        {
            var index = grid.Rows.Add(
                category.Name,
                UiFormatter.FormatCategoryKind(category.Kind),
                ParentName(category.ParentId),
                category.IsArchived ? "TAK" : string.Empty);

            grid.Rows[index].Tag = category.Id;
        }

        FillParentCombo();
    }

    /// <summary>Wczytuje listę możliwych kategorii nadrzędnych.</summary>
    private void FillParentCombo()
    {
        var selected = cmbParent.SelectedItem is ParentOption option ? option.Id : NoParent;

        cmbParent.Items.Clear();
        cmbParent.Items.Add(new ParentOption(NoParent, "(brak)"));
        foreach (var category in _categories)
        {
            cmbParent.Items.Add(new ParentOption(category.Id, category.Name));
        }

        for (var index = 0; index < cmbParent.Items.Count; index++)
        {
            if (cmbParent.Items[index] is ParentOption current && current.Id == selected)
            {
                cmbParent.SelectedIndex = index;
                return;
            }
        }

        cmbParent.SelectedIndex = 0;
    }

    /// <summary>Zwraca nazwę kategorii nadrzędnej.</summary>
    private string ParentName(int? parentId)
    {
        if (!parentId.HasValue)
        {
            return string.Empty;
        }

        var parent = _categories.FirstOrDefault(category => category.Id == parentId.Value);
        return parent?.Name ?? string.Empty;
    }

    /// <summary>Wybrany rodzaj kategorii.</summary>
    private CategoryKind SelectedKind()
        => cmbKind.SelectedItem is KindOption option ? option.Kind : CategoryKind.Expense;

    /// <summary>Wybrana kategoria nadrzędna albo <c>null</c>.</summary>
    private int? SelectedParentId()
        => cmbParent.SelectedItem is ParentOption option && option.Id != NoParent ? option.Id : null;

    /// <summary>Obsługuje odświeżenie listy.</summary>
    private void OnOdswiez(object? sender, EventArgs e) => RefreshData();

    /// <summary>Przygotowuje formularz do wpisania nowej kategorii.</summary>
    private void OnNowy(object? sender, EventArgs e)
    {
        _editedCategoryId = null;
        txtName.Clear();
        cmbKind.SelectedIndex = 0;
        cmbParent.SelectedIndex = 0;
        txtName.Focus();
    }

    /// <summary>Wczytuje wybraną kategorię do formularza.</summary>
    private void OnEdytuj(object? sender, EventArgs e)
    {
        var category = SelectedCategory();
        if (category is null)
        {
            MessageBox.Show(
                this,
                "Najpierw wybierz kategorię z listy.",
                "Brak zaznaczenia",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        _editedCategoryId = category.Id;
        txtName.Text = category.Name;

        for (var index = 0; index < cmbKind.Items.Count; index++)
        {
            if (cmbKind.Items[index] is KindOption option && option.Kind == category.Kind)
            {
                cmbKind.SelectedIndex = index;
                break;
            }
        }

        FillParentCombo();
        for (var index = 0; index < cmbParent.Items.Count; index++)
        {
            if (cmbParent.Items[index] is ParentOption option && option.Id == category.ParentId.GetValueOrDefault(NoParent))
            {
                cmbParent.SelectedIndex = index;
                break;
            }
        }
    }

    /// <summary>Zapisuje kategorię z formularza.</summary>
    private void OnZapisz(object? sender, EventArgs e)
    {
        if (_editedCategoryId.HasValue)
        {
            var category = _categories.FirstOrDefault(item => item.Id == _editedCategoryId.Value);
            if (category is not null)
            {
                category.Name = txtName.Text.Trim();
                category.ParentId = SelectedParentId();

                var updateResult = _services.CategoriesService.Update(category);
                ShowResult(updateResult.Success, updateResult.DescribeError());
            }
        }
        else
        {
            var addResult = _services.CategoriesService.Add(
                txtName.Text,
                SelectedKind(),
                SelectedParentId());

            ShowResult(addResult.Success, addResult.DescribeError());
        }

        _editedCategoryId = null;
        txtName.Clear();
        RefreshData();
    }

    /// <summary>Archiwizuje lub przywraca wybraną kategorię.</summary>
    private void OnArchiwizuj(object? sender, EventArgs e)
    {
        var category = SelectedCategory();
        if (category is null)
        {
            MessageBox.Show(
                this,
                "Najpierw wybierz kategorię z listy.",
                "Brak zaznaczenia",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        var result = _services.CategoriesService.SetArchived(category.Id, !category.IsArchived);
        ShowResult(result.Success, result.DescribeError());
        RefreshData();
    }

    /// <summary>Usuwa wybraną kategorię.</summary>
    private void OnUsun(object? sender, EventArgs e)
    {
        var category = SelectedCategory();
        if (category is null)
        {
            MessageBox.Show(
                this,
                "Najpierw wybierz kategorię z listy.",
                "Brak zaznaczenia",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        var question = $"Czy na pewno usunąć kategorię „{category.Name}”?";
        var answer = MessageBox.Show(
            this,
            question,
            "Potwierdzenie usunięcia",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (answer != DialogResult.Yes)
        {
            return;
        }

        var result = _services.CategoriesService.Delete(category.Id);
        ShowResult(result.Success, result.DescribeError());
        RefreshData();
    }

    /// <summary>Wybrana kategoria z tabeli albo <c>null</c>.</summary>
    private Category? SelectedCategory()
    {
        if (grid.CurrentRow?.Tag is not int categoryId)
        {
            return null;
        }

        return _categories.FirstOrDefault(category => category.Id == categoryId);
    }

    /// <summary>Pokazuje komunikat o wyniku operacji.</summary>
    private void ShowResult(bool success, string message)
    {
        if (success)
        {
            return;
        }

        MessageBox.Show(
            this,
            message,
            "Nie udało się zapisać zmian",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }

    /// <summary>Element listy rodzaju kategorii.</summary>
    private sealed record KindOption(CategoryKind Kind, string Text)
    {
        /// <inheritdoc />
        public override string ToString() => Text;
    }

    /// <summary>Element listy kategorii nadrzędnych.</summary>
    private sealed record ParentOption(int Id, string Text)
    {
        /// <inheritdoc />
        public override string ToString() => Text;
    }
}
