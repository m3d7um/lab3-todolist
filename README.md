# Лабораторная работа №3 — ToDo List

Приложение Windows на .NET 10 MAUI. Код оставлен максимально прямолинейным: MVVM, отдельный сервис, SQLite через Entity Framework Core и тесты xUnit.

## Что умеет приложение

- Добавлять задачи и выбирать для них категорию.
- Отмечать выполнение и возвращать задачу в активные.
- Удалять задачу вместе с её подзадачами.
- Добавлять подзадачи прямо внутри карточки задачи. Подзадача наследует категорию родительской задачи.
- Создавать и удалять категории с цветом в формате `#RRGGBB`.
- Сохранять задачи и категории в локальную SQLite-базу `todolist.db`.
- Показывать все задачи или только активные, а также общий прогресс.

## Структура

- `Core/Models` — модели задачи и категории.
- `Core/Data` — контекст Entity Framework Core.
- `Core/Services` — интерфейс и сервис доступа к данным.
- `UI/ViewModels` — логика представления (MVVM).
- `UI/MainPage.xaml` — разметка интерфейса.
- `Core.Tests` — тесты сервиса с SQLite in-memory.
- `.github/workflows/windows.yml` — тестирование и Windows-сборка.

## Запуск в Visual Studio 2022

1. Установить Visual Studio 2022 с workload «Разработка приложений .NET Multi-platform App UI» и .NET 10 SDK.
2. Открыть `ToDoList.sln`.
3. Выбрать `ToDoList.UI` запускаемым проектом.
4. Выбрать `Windows Machine` и нажать F5.

При первом запуске база данных создаётся автоматически в каталоге данных приложения.

## Запуск тестов

Из корня решения:

```powershell
dotnet restore Core.Tests/ToDoList.Core.Tests.csproj
dotnet test Core.Tests/ToDoList.Core.Tests.csproj -c Release
```

GitHub Actions запускает тесты при push и pull request, затем собирает Windows-приложение. При публикации тега `v*` архив приложения прикрепляется к Release.
