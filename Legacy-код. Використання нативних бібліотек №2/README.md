# LegacyCodeApps (.NET 8, P/Invoke через LibraryImport)

- `MyInfoApp` — Завдання 1: інформація про себе в кількох MessageBox
  (свої дані вписати в масив `pages` у `Program.cs`)
- `BeepApp` — Завдання 2: Beep і MessageBeep з інтервалами

## Запуск (Windows)
    dotnet run --project MyInfoApp
    dotnet run --project BeepApp

## Необов'язково: нативна AOT-збірка
    dotnet publish MyInfoApp -c Release -r win-x64
    dotnet publish BeepApp   -c Release -r win-x64
(потрібні VS Build Tools з компонентом "Desktop development with C++")
