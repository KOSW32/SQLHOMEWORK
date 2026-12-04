using System.Runtime.InteropServices;

namespace GuessNumberApp;

/// <summary>Виклик "успадкованого" (unmanaged) коду Windows API з user32.dll.</summary>
internal static partial class NativeMethods
{
    // Прапорці uType
    public const uint MB_OK = 0x00000000;
    public const uint MB_YESNO = 0x00000004;
    public const uint MB_ICONWARNING = 0x00000030;
    public const uint MB_ICONQUESTION = 0x00000020;
    public const uint MB_ICONINFORMATION = 0x00000040;

    // Значення, що повертає MessageBox
    public const int IDYES = 6;
    public const int IDNO = 7;

    // LibraryImport — source-generated P/Invoke: працює з Native AOT без рефлексії та runtime-маршалінгу
    [LibraryImport("user32.dll", EntryPoint = "MessageBoxW", StringMarshalling = StringMarshalling.Utf16)]
    public static partial int MessageBox(IntPtr hWnd, string text, string caption, uint type);
}
