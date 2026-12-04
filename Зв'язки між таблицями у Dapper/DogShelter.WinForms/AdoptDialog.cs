using DogShelter.Core;

namespace DogShelter.WinForms;

/// <summary>Меню адопції: обрати собаку з притулку та опікуна (існуючого або нового).</summary>
public class AdoptDialog : Form
{
    private readonly ShelterRepository _repo;
    private readonly ComboBox _dogCombo = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 300 };
    private readonly ComboBox _adopterCombo = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 300 };
    private readonly Button _newAdopterButton = new() { Text = "Новий опікун...", AutoSize = true };

    public AdoptDialog(ShelterRepository repo, int? preselectedDogId = null)
    {
        _repo = repo;

        Text = "Адопція собаки";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;

        var ok = new Button { Text = "Забрати собаку", AutoSize = true };
        var cancel = new Button { Text = "Скасувати", AutoSize = true, DialogResult = DialogResult.Cancel };
        ok.Click += (_, _) => Adopt();
        _newAdopterButton.Click += (_, _) => AddAdopter();
        AcceptButton = ok;
        CancelButton = cancel;

        var layout = new TableLayoutPanel { AutoSize = true, ColumnCount = 2, Padding = new Padding(12) };
        layout.Controls.Add(UiHelpers.MakeLabel("Собака:"), 0, 0);
        layout.Controls.Add(_dogCombo, 1, 0);
        layout.Controls.Add(UiHelpers.MakeLabel("Опікун:"), 0, 1);
        layout.Controls.Add(_adopterCombo, 1, 1);
        layout.Controls.Add(_newAdopterButton, 1, 2);

        var buttons = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
        buttons.Controls.Add(cancel);
        buttons.Controls.Add(ok);
        layout.Controls.Add(buttons, 0, 3);
        layout.SetColumnSpan(buttons, 2);
        Controls.Add(layout);

        LoadDogs(preselectedDogId);
        LoadAdopters(null);
    }

    private void LoadDogs(int? selectId)
    {
        var dogs = _repo.GetDogsInShelter();
        _dogCombo.DataSource = dogs;
        if (selectId is int id)
        {
            var index = dogs.FindIndex(d => d.Id == id);
            if (index >= 0) _dogCombo.SelectedIndex = index;
        }
    }

    private void LoadAdopters(int? selectId)
    {
        var adopters = _repo.GetAllAdopters();
        _adopterCombo.DataSource = adopters;
        if (selectId is int id)
        {
            var index = adopters.FindIndex(a => a.Id == id);
            if (index >= 0) _adopterCombo.SelectedIndex = index;
        }
    }

    private void AddAdopter()
    {
        using var dialog = new AdopterEditDialog();
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        var adopter = _repo.AddAdopter(dialog.AdopterName, dialog.Phone);
        LoadAdopters(adopter.Id);
    }

    private void Adopt()
    {
        if (_dogCombo.SelectedItem is not Dog dog)
        {
            UiHelpers.Warn("У притулку немає собак, яких можна забрати.");
            return;
        }
        if (_adopterCombo.SelectedItem is not Adopter adopter)
        {
            UiHelpers.Warn("Оберіть опікуна або створіть нового.");
            return;
        }

        var result = _repo.Adopt(dog.Id, adopter.Id);
        switch (result)
        {
            case AdoptResult.Success:
                UiHelpers.Info($"{adopter.Name} забрав(ла) собаку {dog.Name}.", "Адопція");
                DialogResult = DialogResult.OK;
                break;
            case AdoptResult.AlreadyAdopted:
                UiHelpers.Warn("Цю собаку вже забрали.");
                LoadDogs(null);
                break;
            default:
                UiHelpers.Warn($"Не вдалося виконати адопцію: {result}.");
                break;
        }
    }
}
