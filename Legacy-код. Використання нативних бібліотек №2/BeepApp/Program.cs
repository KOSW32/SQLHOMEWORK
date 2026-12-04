using System.Text;
using BeepApp;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

// Частоти нот (Гц)
const uint C = 523, D = 587, E = 659, F = 698, G = 784, A = 880, B = 988, C2 = 1047;

while (true)
{
    Console.WriteLine();
    Console.WriteLine("===== Звукові сигнали (Beep / MessageBeep) =====");
    Console.WriteLine("1. Гама (Beep, інтервал 200 мс)");
    Console.WriteLine("2. SOS (Beep, коротка і довга тривалість)");
    Console.WriteLine("3. Системні звуки Windows (MessageBeep, інтервал 1 с)");
    Console.WriteLine("4. Серія сигналів із заданим інтервалом");
    Console.WriteLine("5. Мелодія «Ода до радості» (Beep)");
    Console.WriteLine("0. Вихід");
    Console.Write("Ваш вибір: ");

    switch (Console.ReadLine()?.Trim())
    {
        case "1": Scale(); break;
        case "2": Sos(); break;
        case "3": SystemSounds(); break;
        case "4": TimedSeries(); break;
        case "5": Melody(); break;
        case "0": return;
        default: Console.WriteLine("Невірний вибір."); break;
    }
}

void Tone(uint frequency, uint duration)
{
    if (!NativeMethods.Beep(frequency, duration))
        Console.WriteLine("Beep не спрацював (немає звукового пристрою?).");
}

void Scale()
{
    foreach (var note in new[] { C, D, E, F, G, A, B, C2 })
    {
        Tone(note, 300);
        Thread.Sleep(200); // інтервал між сигналами
    }
}

void Sos()
{
    const uint dot = 150, dash = 450;
    foreach (var group in new[] { new[] { dot, dot, dot }, new[] { dash, dash, dash }, new[] { dot, dot, dot } })
    {
        foreach (var duration in group)
        {
            Tone(1000, duration);
            Thread.Sleep(100);   // пауза між сигналами букви
        }
        Thread.Sleep(500);       // пауза між літерами
    }
}

void SystemSounds()
{
    var sounds = new (string Name, uint Type)[]
    {
        ("Простий сигнал",   NativeMethods.MB_SIMPLEBEEP),
        ("Information",      NativeMethods.MB_ICONASTERISK),
        ("Warning",          NativeMethods.MB_ICONEXCLAMATION),
        ("Error",            NativeMethods.MB_ICONHAND),
        ("Question",         NativeMethods.MB_ICONQUESTION),
        ("Стандартний (OK)", NativeMethods.MB_OK)
    };

    foreach (var (name, type) in sounds)
    {
        Console.WriteLine($"MessageBeep: {name}");
        NativeMethods.MessageBeep(type);
        Thread.Sleep(1000); // MessageBeep не блокує, тому чекаємо, щоб звуки не накладались
    }
}

void TimedSeries()
{
    var count = ReadInt("Кількість сигналів (1–50): ", 1, 50);
    var interval = ReadInt("Інтервал між сигналами, мс (100–10000): ", 100, 10000);

    for (var i = 1; i <= count; i++)
    {
        Console.WriteLine($"Сигнал {i}/{count}");
        // частота зростає з кожним сигналом: 400, 500, 600 ... Гц
        Tone((uint)(400 + (i - 1) * 100), 200);
        NativeMethods.MessageBeep(NativeMethods.MB_ICONASTERISK);
        if (i < count) Thread.Sleep(interval);
    }
}

void Melody()
{
    // E E F G | G F E D | C C D E | E. D D
    var notes = new (uint Freq, uint Duration)[]
    {
        (E, 300), (E, 300), (F, 300), (G, 300),
        (G, 300), (F, 300), (E, 300), (D, 300),
        (C, 300), (C, 300), (D, 300), (E, 300),
        (E, 450), (D, 150), (D, 600)
    };
    foreach (var (freq, duration) in notes)
    {
        Tone(freq, duration);
        Thread.Sleep(50);
    }
}

int ReadInt(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out var value) && value >= min && value <= max) return value;
        Console.WriteLine($"Введіть ціле число від {min} до {max}.");
    }
}
