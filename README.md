# Todo-приложение

Веб (HttpListener) и десктоп (WPF) версии на общей логике. C#, MySQL, без ORM.

## Архитектура

```
Todo.Core/       модели, интерфейсы, сервисы
Todo.Data/       работа с MySQL (ADO.NET)
Todo.Web/        HttpListener
Todo.Desktop/    WPF

Web / Desktop -> Core <- Data
```

Core ничего не знает о MySQL, HTTP и WPF. Data реализует интерфейсы из Core. Web и Desktop вызывают только сервисы из Core.

## ER-диаграмма

```mermaid
erDiagram
    users ||--o{ todos : has
    users {
        int id PK
        varchar login
        varchar password
        datetime created_at
    }
    todos {
        int id PK
        int user_id FK
        varchar title
        text description
        bool is_done
        datetime created_at
    }
```

## Запуск

1. Выполнить `database.sql` в MySQL.
2. В `Todo.Data/Database.cs` указать свой пароль MySQL.
3. Веб: `dotnet run --project Todo.Web`, открыть http://localhost:8080/
4. Десктоп: `dotnet run --project Todo.Desktop`
