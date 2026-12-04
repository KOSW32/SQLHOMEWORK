using System.Runtime.InteropServices;

namespace MyInfoApp;

/// <summary>Виклик "успадкованого" (unmanaged) коду Windows API з user32.dll.</summary>
internal static partial class NativeMethods
{
    // Кнопки та іконки (uType)
    public const uint MB_OKCANCEL = 0x00000001;
    public const uint MB_ICONINFORMATION = 0x00000040;

    // Значення, що повертає MessageBox
    public const int IDOK = 1;
    public const int IDCANCEL = 2;

    [LibraryImport("user32.dll", EntryPoint = "MessageBoxW", StringMarshalling = StringMarshalling.Utf16)]
    public static partial int MessageBox(IntPtr hWnd, string text, string caption, uint type);
}
