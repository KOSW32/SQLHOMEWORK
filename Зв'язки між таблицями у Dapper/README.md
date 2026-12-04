# DogShelter (.NET 8 + SQLite + WinForms)

- `DogShelter.Core` — моделі `Dog`, `Adopter`, `ShelterRepository` (SQLite)
- `DogShelter.WinForms` — інтерфейс (потрібен Windows)

БД: `%LocalAppData%\DogShelter\shelter.db` (створюється автоматично).

Зв'язок 1 : N: у таблиці `Dogs` є зовнішній ключ `AdopterId -> Adopters(Id)`.
Один опікун може мати багато собак, а в собаки може бути лише один `AdopterId`.

## Запуск
    dotnet run --project DogShelter.WinForms
або відкрийте `DogShelter.sln` у Visual Studio 2022.
