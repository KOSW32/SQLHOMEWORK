using Library.Core;

namespace Library.WinForms;

public class MainForm : Form
{
    private readonly BookRepository _repo = new();

    private readonly ComboBox _searchBy = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 110 };
    private readonly TextBox _searchText = new() { Width = 220 };
    private readonly Button _searchButton = new() { Text = "Знайти", AutoSize = true };
    private readonly Button _showAllButton = new() { Text = "Показати всі", AutoSize = true };

    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        RowHeadersVisible = false
    };

    private readonly TextBox _titleBox = new() { Width = 220 };
    private readonly TextBox _authorBox = new() { Width = 180 };
    private readonly Button _addButton = new() { Text = "Додати", AutoSize = true };
    private readonly Button _updateButton = new() { Text = "Оновити", AutoSize = true };
    private readonly Button _deleteButton = new() { Text = "Видалити", AutoSize = true };

    public MainForm()
    {
        Text = "Бібліотека";
        Width = 900;
        Height = 560;
        StartPosition = FormStartPosition.CenterScreen;

        _searchBy.Items.AddRange(new object[] { "Назва", "Автор", "Id" });
        _searchBy.SelectedIndex = 0;

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(10) };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var searchPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = false };
        searchPanel.Controls.Add(MakeLabel("Пошук за:"));
        searchPanel.Controls.Add(_searchBy);
        searchPanel.Controls.Add(_searchText);
        searchPanel.Controls.Add(_searchButton);
        searchPanel.Controls.Add(_showAllButton);

        var editPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
        editPanel.Controls.Add(MakeLabel("Назва:"));
        editPanel.Controls.Add(_titleBox);
        editPanel.Controls.Add(MakeLabel("Автор:"));
        editPanel.Controls.Add(_authorBox);
        editPanel.Controls.Add(_addButton);
        editPanel.Controls.Add(_updateButton);
        editPanel.Controls.Add(_deleteButton);

        layout.Controls.Add(searchPanel, 0, 0);
        layout.Controls.Add(_grid, 0, 1);
        layout.Controls.Add(editPanel, 0, 2);
        Controls.Add(layout);

        _searchButton.Click += (_, _) => Search();
        _searchText.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Search(); }
        };
        _showAllButton.Click += (_, _) => { _searchText.Clear(); LoadBooks(_repo.GetAll()); };
        _addButton.Click += (_, _) => AddBook();
        _updateButton.Click += (_, _) => UpdateBook();
        _deleteButton.Click += (_, _) => DeleteBook();
        _grid.SelectionChanged += (_, _) => FillEditFieldsFromSelection();

        LoadBooks(_repo.GetAll());
    }

    private static Label MakeLabel(string text) =>
        new() { Text = text, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(6, 8, 3, 0) };

    private Book? SelectedBook => _grid.CurrentRow?.DataBoundItem as Book;

    private void LoadBooks(List<Book> books)
    {
        _grid.DataSource = books;
        if (_grid.Columns.Count >= 3)
        {
            _grid.Columns["Id"]!.HeaderText = "Id";
            _grid.Columns["Id"]!.FillWeight = 20;
            _grid.Columns["Title"]!.HeaderText = "Назва";
            _grid.Columns["Author"]!.HeaderText = "Автор";
        }
        if (books.Count == 0) { _titleBox.Clear(); _authorBox.Clear(); }
    }

    private void FillEditFieldsFromSelection()
    {
        var book = SelectedBook;
        if (book is null) return;
        _titleBox.Text = book.Title;
        _authorBox.Text = book.Author;
    }

    private void Search()
    {
        var query = _searchText.Text.Trim();
        if (query.Length == 0)
        {
            LoadBooks(_repo.GetAll());
            return;
        }

        switch (_searchBy.SelectedIndex)
        {
            case 0:
                LoadBooks(_repo.FindByTitle(query));
                break;
            case 1:
                LoadBooks(_repo.FindByAuthor(query));
                break;
            default:
                if (!int.TryParse(query, out var id))
                {
                    MessageBox.Show("Id має бути цілим числом.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var book = _repo.GetById(id);
                LoadBooks(book is null ? new List<Book>() : new List<Book> { book });
                break;
        }
    }

    private bool ValidateFields(out string title, out string author)
    {
        title = _titleBox.Text.Trim();
        author = _authorBox.Text.Trim();
        if (title.Length == 0 || author.Length == 0)
        {
            MessageBox.Show("Заповніть назву та автора.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        return true;
    }

    private void AddBook()
    {
        if (!ValidateFields(out var title, out var author)) return;
        _repo.Add(title, author);
        _titleBox.Clear();
        _authorBox.Clear();
        LoadBooks(_repo.GetAll());
    }

    private void UpdateBook()
    {
        var book = SelectedBook;
        if (book is null)
        {
            MessageBox.Show("Оберіть книгу в таблиці.", "Оновлення", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (!ValidateFields(out var title, out var author)) return;

        _repo.Update(book.Id, title, author);
        LoadBooks(_repo.GetAll());
    }

    private void DeleteBook()
    {
        var book = SelectedBook;
        if (book is null)
        {
            MessageBox.Show("Оберіть книгу в таблиці.", "Видалення", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var answer = MessageBox.Show($"Видалити книгу \"{book.Title}\"?", "Підтвердження",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        _repo.Delete(book.Id);
        LoadBooks(_repo.GetAll());
    }
}
