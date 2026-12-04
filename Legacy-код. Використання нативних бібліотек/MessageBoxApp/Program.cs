using System.Text;
using MessageBoxApp;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

Console.WriteLine("Введіть повідомлення — воно з'явиться у вікні MessageBox.");
Console.WriteLine("Порожній рядок — вихід.");

while (true)
{
    Console.Write("> ");
    var text = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(text)) break;

    NativeMethods.MessageBox(IntPtr.Zero, text, "Повідомлення", NativeMethods.MB_OK | NativeMethods.MB_ICONINFORMATION);
}
