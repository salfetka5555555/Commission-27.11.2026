# Budget Calculator

Учебный REST API на C# и ASP.NET Core (.NET 8). Проект рассчитывает стоимость услуги по дневной ставке, количеству дней и признаку включения страховки.

## Структура репозитория

```text
.
├── BudgetCalculator.sln
├── src/
│   └── BudgetCalculator/
│       ├── Controllers/
│       │   └── BudgetController.cs
│       ├── Models/
│       │   ├── BudgetRequest.cs
│       │   └── BudgetCalculationResponse.cs
│       ├── Properties/
│       │   └── launchSettings.json
│       ├── appsettings.json
│       ├── BudgetCalculator.csproj
│       └── Program.cs
├── tests/
│   └── BudgetCalculator.Tests/
│       ├── BudgetCalculator.Tests.csproj
│       └── BudgetControllerTests.cs
├── .github/
│   └── workflows/
│       └── dotnet.yml
├── .gitignore
└── README.md
```

### Назначение каталогов

- `src/` — исходный код приложения.
- `tests/` — отдельные проекты автоматизированных тестов.
- `.github/workflows/` — сценарии автоматической проверки в GitHub Actions.
- `BudgetCalculator.sln` — solution, объединяющий приложение и тестовый проект.

Сгенерированные каталоги `bin/`, `obj/`, `TestResults/` и `coverage-report/` не хранятся в Git: они создаются во время сборки и тестирования и исключены через `.gitignore`.

## Требования

- .NET 8 SDK.
- Интернет при первом восстановлении NuGet-зависимостей.

Проверить SDK:

```bash
dotnet --version
```

## Сборка и тесты

Команды выполнять из корневого каталога, где расположен `BudgetCalculator.sln`:

```bash
dotnet restore
dotnet build
dotnet test
```

Ожидаемый результат тестирования: 5 пройденных тестов, 0 ошибок.

## Запуск API

```bash
dotnet run --project src/BudgetCalculator/BudgetCalculator.csproj
```

В конфигурации разработки приложение слушает `http://localhost:5000`.

### Пример запроса

Метод: `POST`  
Адрес: `http://localhost:5000/api/budget/calculate`  
Заголовок: `Content-Type: application/json`

Тело запроса:

```json
{
  "dailyCost": 100,
  "days": 5,
  "includeInsurance": true
}
```

Ожидаемый ответ `200 OK`:

```json
{
  "totalAmount": 525.00
}
```

Если `days` меньше или равно нулю, API возвращает `400 Bad Request`.

## Сценарии автоматических тестов

| Тест | Входные данные | Ожидаемый результат |
|---|---|---|
| Обычный расчёт | 100 × 5, страховка выключена | 500 |
| Расчёт со страховкой | 100 × 5, страховка включена | 525 |
| Отрицательное число дней | Days = -1 | HTTP 400 |
| Нулевая дневная стоимость | 0 × 5 | 0 |
| Дробная стоимость | 100.50 × 3 | 301.50 |

Тесты вызывают метод контроллера напрямую. Это модульные тесты контроллера, а не сквозные HTTP-интеграционные тесты всего запущенного сервера.

## Покрытие кода

Сбор данных покрытия:

```bash
dotnet test --collect:"XPlat Code Coverage"
```

Установка ReportGenerator:

```bash
dotnet tool install -g dotnet-reportgenerator-globaltool
```

Создание HTML-отчёта:

```bash
reportgenerator "-reports:tests/BudgetCalculator.Tests/TestResults/*/coverage.cobertura.xml" "-targetdir:coverage-report" "-reporttypes:Html"
```

Открыть `coverage-report/index.html` в браузере.

## Основные технологии

- **C#** — язык реализации логики.
- **.NET 8** — платформа сборки и выполнения.
- **ASP.NET Core** — веб-фреймворк для HTTP API.
- **xUnit** — фреймворк модульного тестирования.
- **Microsoft.NET.Test.Sdk** — инфраструктура запуска тестов.
- **Coverlet** — сбор данных о покрытии.
- **ReportGenerator** — преобразование покрытия в HTML.

## Принцип расчёта

Базовая сумма:

```text
DailyCost × Days
```

Если `IncludeInsurance = true`, сумма умножается на `1.05`, то есть увеличивается на 5%.

Для денежных вычислений применяется тип `decimal`.
