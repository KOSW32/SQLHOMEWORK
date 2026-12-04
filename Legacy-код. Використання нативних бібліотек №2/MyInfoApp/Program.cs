using MyInfoApp;

// ======================================================================
//  ЗАМІНІТЬ ЗНАЧЕННЯ НИЖЧЕ НА СВОЇ ДАНІ — кожен елемент = окремий MessageBox
// ======================================================================
var pages = new (string Title, string Text)[]
{
    ("Хто я",       "ПІБ: Прізвище Ім'я По батькові\nДата народження: 01.01.2005"),
    ("Навчання",    "Університет: Назва університету\nСпеціальність: Інженерія програмного забезпечення\nКурс / група: 3 курс, ПЗ-31"),
    ("Місто",       "Одеса, Україна"),
    ("Навички",     "C# / .NET, WinForms, EF Core, Dapper\nReact + TypeScript\nSQL"),
    ("Захоплення",  "Програмування, настільні ігри, подорожі"),
    ("Контакти",    "Email: name@example.com\nTelegram: @username")
};

for (var i = 0; i < pages.Length; i++)
{
    var caption = $"Про мене ({i + 1}/{pages.Length}): {pages[i].Title}";
    var isLast = i == pages.Length - 1;
    var text = isLast ? pages[i].Text : pages[i].Text + "\n\nOK — далі, Скасувати — вийти.";

    var result = NativeMethods.MessageBox(IntPtr.Zero, text, caption,
        NativeMethods.MB_OKCANCEL | NativeMethods.MB_ICONINFORMATION);

    if (result == NativeMethods.IDCANCEL) break;
}
