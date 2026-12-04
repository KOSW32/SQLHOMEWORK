namespace DogShelter.WinForms;

internal static class UiHelpers
{
    public static DataGridView CreateGrid() => new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AutoGenerateColumns = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        RowHeadersVisible = false
    };

    public static void AddColumn(DataGridView grid, string header, string property, float weight = 100)
    {
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = header,
            DataPropertyName = property,
            FillWeight = weight
        });
    }

    public static Label MakeLabel(string text) =>
        new() { Text = text, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(6, 8, 3, 0) };

    public static void Warn(string message, string title = "Помилка") =>
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void Info(string message, string title = "Інформація") =>
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
}
