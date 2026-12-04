using System.Text.RegularExpressions;

namespace DogShelter.WinForms;

/// <summary>Діалог введення даних нового опікуна (ім'я + номер телефону).</summary>
public class AdopterEditDialog : Form
{
    private readonly TextBox _nameBox = new() { Width = 240 };
    private readonly TextBox _phoneBox = new() { Width = 240, PlaceholderText = "+380501234567" };

    public string AdopterName => _nameBox.Text.Trim();
    public string Phone => _phoneBox.Text.Trim();

    public AdopterEditDialog()
    {
        Text = "Новий опікун";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;

        var ok = new Button { Text = "Зберегти", AutoSize = true };
        var cancel = new Button { Text = "Скасувати", AutoSize = true, DialogResult = DialogResult.Cancel };
        ok.Click += (_, _) => TryAccept();
        AcceptButton = ok;
        CancelButton = cancel;

        var layout = new TableLayoutPanel { AutoSize = true, ColumnCount = 2, Padding = new Padding(12) };
        layout.Controls.Add(UiHelpers.MakeLabel("Ім'я:"), 0, 0);
        layout.Controls.Add(_nameBox, 1, 0);
        layout.Controls.Add(UiHelpers.MakeLabel("Телефон:"), 0, 1);
        layout.Controls.Add(_phoneBox, 1, 1);

        var buttons = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
        buttons.Controls.Add(cancel);
        buttons.Controls.Add(ok);
        layout.Controls.Add(buttons, 0, 2);
        layout.SetColumnSpan(buttons, 2);

        Controls.Add(layout);
    }

    private void TryAccept()
    {
        if (AdopterName.Length == 0)
        {
            UiHelpers.Warn("Введіть ім'я опікуна.");
            return;
        }
        if (!Regex.IsMatch(Phone, @"^[\d\s\+\-\(\)]{7,20}$"))
        {
            UiHelpers.Warn("Введіть коректний номер телефону (7–20 символів: цифри, +, -, дужки, пробіли).");
            return;
        }
        DialogResult = DialogResult.OK;
    }
}
