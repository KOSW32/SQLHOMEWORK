using System.Runtime.InteropServices;

namespace BeepApp;

/// <summary>Звукові функції Windows API (unmanaged-код).</summary>
internal static partial class NativeMethods
{
    // Типи системних звуків для MessageBeep
    public const uint MB_SIMPLEBEEP = 0xFFFFFFFF; // простий сигнал динаміка
    public const uint MB_OK = 0x00000000;
    public const uint MB_ICONHAND = 0x00000010;        // Error
    public const uint MB_ICONQUESTION = 0x00000020;    // Question
    public const uint MB_ICONEXCLAMATION = 0x00000030; // Warning
    public const uint MB_ICONASTERISK = 0x00000040;    // Information

    /// <summary>Beep: тон заданої частоти (37–32767 Гц) і тривалості (мс). Виконується синхронно.</summary>
    [LibraryImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool Beep(uint dwFreq, uint dwDuration);

    /// <summary>MessageBeep: програє системний звук, прив'язаний до типу повідомлення.</summary>
    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool MessageBeep(uint uType);
}
