# Lab 3 — ToDo List

Windows-приложение на .NET 10 MAUI. Реализованы MVVM, SQLite через Entity Framework Core, категории, подзадачи и тесты сервиса.

## Запуск

1. Установить Visual Studio 2022 с workload «Разработка приложений .NET Multi-platform App UI» и .NET 10 SDK.
2. Открыть `ToDoList.sln`.
3. Назначить `ToDoList.UI` запускаемым проектом.
4. Выбрать `Windows Machine` и нажать F5.

При первом запуске база данных SQLite создаётся автоматически в каталоге данных приложения.

## Структура

- `UI` — MAUI-интерфейс и ViewModel.
- `Core` — модели, контекст EF Core и сервис работы с данными.
- `Core.Tests` — тесты сервиса с временной SQLite-базой в памяти.

## Запуск тестов

```powershell
dotnet test Core.Tests/ToDoList.Core.Tests.csproj -c Release
```

В репозитории размещены исходники без `bin`, `obj` и `.vs`. Автоматические сборки и релизы для этой версии не настроены.
