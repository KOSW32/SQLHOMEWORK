using DogShelter.Core;

namespace DogShelter.WinForms;

/// <summary>Опікуни та собаки, яких вони забрали (зв'язок «один до багатьох»).</summary>
public class AdoptersForm : Form
{
    private readonly ShelterRepository _repo;
    private readonly DataGridView _adoptersGrid = UiHelpers.CreateGrid();
    private readonly DataGridView _dogsGrid = UiHelpers.CreateGrid();

    public AdoptersForm(ShelterRepository repo)
    {
        _repo = repo;

        Text = "Опікуни";
        Width = 800;
        Height = 560;
        StartPosition = FormStartPosition.CenterParent;

        UiHelpers.AddColumn(_adoptersGrid, "Id", nameof(Adopter.Id), 15);
        UiHelpers.AddColumn(_adoptersGrid, "Ім'я", nameof(Adopter.Name), 40);
        UiHelpers.AddColumn(_adoptersGrid, "Телефон", nameof(Adopter.Phone), 30);
        UiHelpers.AddColumn(_adoptersGrid, "Собак", nameof(Adopter.DogsCount), 15);

        UiHelpers.AddColumn(_dogsGrid, "Id", nameof(Dog.Id), 15);
        UiHelpers.AddColumn(_dogsGrid, "Кличка", nameof(Dog.Name), 35);
        UiHelpers.AddColumn(_dogsGrid, "Вік", nameof(Dog.Age), 15);
        UiHelpers.AddColumn(_dogsGrid, "Порода", nameof(Dog.Breed), 35);

        var top = new GroupBox { Text = "Опікуни", Dock = DockStyle.Fill };
        top.Controls.Add(_adoptersGrid);
        var bottom = new GroupBox { Text = "Собаки вибраного опікуна", Dock = DockStyle.Fill };
        bottom.Controls.Add(_dogsGrid);

        var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal };
        split.Panel1.Controls.Add(top);
        split.Panel2.Controls.Add(bottom);
        Controls.Add(split);

        _adoptersGrid.SelectionChanged += (_, _) => ShowDogsOfSelected();
        Load += (_, _) =>
        {
            split.SplitterDistance = split.Height / 2;
            LoadAdopters();
        };
    }

    private void LoadAdopters()
    {
        _adoptersGrid.DataSource = _repo.GetAllAdopters();
        ShowDogsOfSelected();
    }

    private void ShowDogsOfSelected()
    {
        _dogsGrid.DataSource = (_adoptersGrid.CurrentRow?.DataBoundItem as Adopter)?.Dogs ?? new List<Dog>();
    }
}
