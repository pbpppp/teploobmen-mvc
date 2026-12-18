# Теплообмен в плотном продуваемом слое

Учебное веб-приложение на ASP.NET Core MVC для расчета теплообмена
в противоточном движении кусковых материалов и газов. Вариант 14.

## Стек

- .NET 8, ASP.NET Core MVC;
- Entity Framework Core 8.0.34 + SQLite;
- Bootstrap 5.3;
- Chart.js 4.4.7;
- xUnit.

## Структура

```
TeploobmenLib        — расчетная библиотека
TeploobmenWeb        — MVC-приложение
TeploobmenLib.Tests  — тесты расчетного модуля и веб-приложения
```

## Запуск

```bash
dotnet restore
dotnet run --project TeploobmenWeb --urls http://localhost:5124
```

Приложение откроется на <http://localhost:5124>. База `Teploobmen.db`
создается автоматически при первом запуске.

## Тесты

```bash
dotnet test
```

Проверяются расчет, форма, сохранение вариантов, авторизация и ввод
дробных чисел с запятой или точкой.

Студент: Некрасов В.А., группа НМТ-343901, 2026.
