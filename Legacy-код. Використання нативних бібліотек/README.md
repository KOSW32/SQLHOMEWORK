# NativeMessageBox (.NET 8, P/Invoke + Native AOT)

- `MessageBoxApp` — Завдання 1: текст з консолі -> MessageBox
- `GuessNumberApp` — Завдання 2: комп'ютер вгадує число 0–100 (MessageBox), повторна гра

## Вимоги для AOT-збірки (Windows x64)
- .NET 8 SDK
- Visual Studio 2022 / Build Tools з компонентом "Desktop development with C++"

## Запуск
    dotnet run --project MessageBoxApp
    dotnet run --project GuessNumberApp

## AOT-збірка
    dotnet publish MessageBoxApp   -c Release -r win-x64
    dotnet publish GuessNumberApp  -c Release -r win-x64

Готовий нативний .exe (без .NET Runtime):
`<проєкт>\bin\Release\net8.0\win-x64\publish\<проєкт>.exe`
