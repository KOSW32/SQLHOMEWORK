using GuessNumberApp;
using static GuessNumberApp.NativeMethods;

const string Title = "Вгадай число";

do
{
    PlayRound();
}
while (Ask("Зіграти ще раз?") == IDYES);

static void PlayRound()
{
    Show("Загадайте число від 0 до 100 і натисніть OK.\nЯ спробую його вгадати!", MB_OK | MB_ICONINFORMATION);

    int low = 0, high = 100, attempts = 0;

    while (true)
    {
        if (low > high)
        {
            Show("Схоже, у відповідях була помилка — такого числа не існує.\nСпробуйте ще раз.", MB_OK | MB_ICONWARNING);
            return;
        }

        var guess = (low + high) / 2; // бінарний пошук: не більше 7 спроб
        attempts++;

        if (Ask($"Це число {guess}?") == IDYES)
        {
            Show($"Ура! Я вгадав число {guess}.\nКількість спроб: {attempts}.", MB_OK | MB_ICONINFORMATION);
            return;
        }

        if (Ask($"Ваше число БІЛЬШЕ за {guess}?\n\nТак — більше, Ні — менше.") == IDYES)
            low = guess + 1;
        else
            high = guess - 1;
    }
}

static int Ask(string text) => MessageBox(IntPtr.Zero, text, Title, MB_YESNO | MB_ICONQUESTION);

static void Show(string text, uint flags) => MessageBox(IntPtr.Zero, text, Title, flags);
