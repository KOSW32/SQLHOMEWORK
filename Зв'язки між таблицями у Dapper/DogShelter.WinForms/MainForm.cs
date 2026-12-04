using DogShelter.Core;

namespace DogShelter.WinForms;

public class MainForm : Form
{
    private readonly ShelterRepository _repo = new();

    private readonly ComboBox _viewFilter = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
    private readonly ComboBox _searchBy = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 90 };
    private readonly TextBox _searchText = new() { Width = 180 };
    private readonly Button _searchButton = new() { Text = "Знайти", AutoSize = true };
    private readonly Button _resetButton = new() { Text = "Скинути", AutoSize = true };

    private readonly DataGridView _grid = UiHelpers.CreateGrid();

    private readonly TextBox _nameBox = new() { Width = 120 };
    private readonly NumericUpDown _ageBox = new() { Width = 60, Minimum = 0, Maximum = 30 };
    private readonly TextBox _breedBox = new() { Width = 140 };
    private readonly Button _addButton = new() { Text = "Додати собаку", AutoSize = true };
    private readonly Button _adoptButton = new() { Text = "Забрати собаку...", AutoSize = true };

    public MainForm()
    {
        Text = "Притулок для собак";
        Width = 960;
        Height = 600;
        StartPosition = FormStartPosition.CenterScreen;

        _viewFilter.Items.AddRange(new object[] { "Усі", "В притулку", "Забрані" });
        _viewFilter.SelectedIndex = 0;
        _searchBy.Items.AddRange(new object[] { "Кличка", "Id", "Порода" });
        _searchBy.SelectedIndex = 0;

        UiHelpers.AddColumn(_grid, "Id", nameof(Dog.Id), 8);
        UiHelpers.AddColumn(_grid, "Кличка", nameof(Dog.Name), 20);
        UiHelpers.AddColumn(_grid, "Вік", nameof(Dog.Age), 8);
        UiHelpers.AddColumn(_grid, "Порода", nameof(Dog.Breed), 22);
        UiHelpers.AddColumn(_grid, "Статус", nameof(Dog.StatusText), 14);
        UiHelpers.AddColumn(_grid, "Опікун", nameof(Dog.AdopterName), 28);

        // ---------- меню ----------
        var menu = new MenuStrip();

        var fileMenu = new ToolStripMenuItem("Файл");
        fileMenu.DropDownItems.Add("Вихід", null, (_, _) => Close());

        var dogsMenu = new ToolStripMenuItem("Собаки");
        dogsMenu.DropDownItems.Add("Переглянути всіх", null, (_, _) => SetView(0));
        dogsMenu.DropDownItems.Add("Переглянути тих, що в притулку", null, (_, _) => SetView(1));
        dogsMenu.DropDownItems.Add("Переглянути забраних", null, (_, _) => SetView(2));

        var adoptersMenu = new ToolStripMenuItem("Опікуни");
        adoptersMenu.DropDownItems.Add("Додати опікуна...", null, (_, _) => AddAdopter());
        adoptersMenu.DropDownItems.Add("Опікуни та їхні собаки...", null, (_, _) => ShowAdopters());

        var adoptionMenu = new ToolStripMenuItem("Адопція");
        adoptionMenu.DropDownItems.Add("Забрати собаку...", null, (_, _) => OpenAdoptDialog());

        menu.Items.AddRange(new ToolStripItem[] { fileMenu, dogsMenu, adoptersMenu, adoptionMenu });
        MainMenuStrip = menu;

        // ---------- панелі ----------
        var searchPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
        searchPanel.Controls.Add(UiHelpers.MakeLabel("Показати:"));
        searchPanel.Controls.Add(_viewFilter);
        searchPanel.Controls.Add(UiHelpers.MakeLabel("Пошук за:"));
        searchPanel.Controls.Add(_searchBy);
        searchPanel.Controls.Add(_searchText);
        searchPanel.Controls.Add(_searchButton);
        searchPanel.Controls.Add(_resetButton);

        var editPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
        editPanel.Controls.Add(UiHelpers.MakeLabel("Кличка:"));
        editPanel.Controls.Add(_nameBox);
        editPanel.Controls.Add(UiHelpers.MakeLabel("Вік:"));
        editPanel.Controls.Add(_ageBox);
        editPanel.Controls.Add(UiHelpers.MakeLabel("Порода:"));
        editPanel.Controls.Add(_breedBox);
        editPanel.Controls.Add(_addButton);
        editPanel.Controls.Add(_adoptButton);

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(10) };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(searchPanel, 0, 0);
        layout.Controls.Add(_grid, 0, 1);
        layout.Controls.Add(editPanel, 0, 2);

        Controls.Add(layout);
        Controls.Add(menu); // меню додається останнім — щоб стати зверху

        // ---------- події ----------
        _viewFilter.SelectedIndexChanged += (_, _) => Reload();
        _searchButton.Click += (_, _) => Reload();
        _searchText.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Reload(); }
        };
        _resetButton.Click += (_, _) =>
        {
            _searchText.Clear();
            _viewFilter.SelectedIndex = 0;
            Reload();
        };
        _addButton.Click += (_, _) => AddDog();
        _adoptButton.Click += (_, _) => OpenAdoptDialog((_grid.CurrentRow?.DataBoundItem as Dog)?.Id);

        Reload();
    }

    private void SetView(int index)
    {
        if (_viewFilter.SelectedIndex == index) Reload();
        else _viewFilter.SelectedIndex = index; // спрацює SelectedIndexChanged -> Reload
    }

    /// <summary>Завантажує собак з урахуванням фільтра «Показати» та пошуку.</summary>
    private void Reload()
    {
        var query = _searchText.Text.Trim();
        List<Dog> dogs;

        if (query.Length == 0)
        {
            dogs = _viewFilter.SelectedIndex switch
            {
                1 => _repo.GetDogsInShelter(),
                2 => _repo.GetAdoptedDogs(),
                _ => _repo.GetAllDogs()
            };
        }
        else
        {
            switch (_searchBy.SelectedIndex)
            {
                case 0:
                    dogs = _repo.FindDogsByName(query);
                    break;
                case 1:
                    if (!int.TryParse(query, out var id))
                    {
                        UiHelpers.Warn("Id має бути цілим числом.");
                        return;
                    }
                    var dog = _repo.GetDogById(id);
                    dogs = dog is null ? new List<Dog>() : new List<Dog> { dog };
                    break;
                default:
                    dogs = _repo.FindDogsByBreed(query);
                    break;
            }

            // результат пошуку додатково фільтруємо за статусом
            dogs = _viewFilter.SelectedIndex switch
            {
                1 => dogs.Where(d => !d.IsAdopted).ToList(),
                2 => dogs.Where(d => d.IsAdopted).ToList(),
                _ => dogs
            };
        }

        _grid.DataSource = dogs;
    }

    private void AddDog()
    {
        var name = _nameBox.Text.Trim();
        var breed = _breedBox.Text.Trim();
        if (name.Length == 0 || breed.Length == 0)
        {
            UiHelpers.Warn("Заповніть кличку та породу.");
            return;
        }

        _repo.AddDog(name, (int)_ageBox.Value, breed);
        _nameBox.Clear();
        _breedBox.Clear();
        _ageBox.Value = 0;
        Reload();
    }

    private void OpenAdoptDialog(int? preselectedDogId = null)
    {
        if (_repo.GetDogsInShelter().Count == 0)
        {
            UiHelpers.Info("У притулку зараз немає собак, яких можна забрати.", "Адопція");
            return;
        }

        using var dialog = new AdoptDialog(_repo, preselectedDogId);
        if (dialog.ShowDialog(this) == DialogResult.OK) Reload();
    }

    private void AddAdopter()
    {
        using var dialog = new AdopterEditDialog();
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        var adopter = _repo.AddAdopter(dialog.AdopterName, dialog.Phone);
        UiHelpers.Info($"Опікуна {adopter.Name} додано (Id = {adopter.Id}).");
    }

    private void ShowAdopters()
    {
        using var form = new AdoptersForm(_repo);
        form.ShowDialog(this);
    }
}
