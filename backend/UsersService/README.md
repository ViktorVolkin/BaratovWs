# UsersService Structure

## 📁 Описание папок

| Папка | Назначение | Что внутри |
|-------|------------|------------|
| **Domain/Models** | Сущности предметной области | Классы `User`, `Sessions` (чистые свойства, без логики БД) |
| **Application/DTOs** | Транспортные объекты | `RegisterDto`, `LoginDto`, `UserProfileDto` (то, что летает в JSON) |
| **Application/Services** | Бизнес-логика | Интерфейсы `IUserService` и их реализация (хэширование паролей, генерация JWT) |
| **Infrastructure/Data** | Доступ к данным | `AppDbContext` (настройка EF Core, связи, конфигурация полей) |
| **Infrastructure/Migrations** | Миграции БД | Файлы истории изменений схемы БД (генерируются автоматически) |
| **Controllers** | HTTP endpoints | `AuthController` (обработка запросов `/api/auth/...`) |
| **Properties** | Настройки запуска | `launchSettings.json` (порты, профили среды) |

## 🗄 База данных
- Провайдер: **PostgreSQL**
- Строка подключения хранится в `appsettings.json` -> `ConnectionStrings:DefaultConnection`
- Для применения миграций в коде используется `db.Database.Migrate()` в `Program.cs`

## 🔐 Авторизация
- Алгоритм паролей: **BCrypt**
- Токены: **JWT** (Stateless)
- Валидация токена происходит автоматически через атрибут `[Authorize]` в контроллерах

## 🔄 Взаимодействие с другими сервисами
- Пока реализуется через прямой HTTP вызов.
- В будущем здесь будет настроен **MassTransit + RabbitMQ** для асинхронных событий (например, `UserCreated`).

## ▶️ Быстрый старт
1. Убедись, что PostgreSQL запущен.
2. Создай миграцию: `dotnet ef migrations add Init -o Infrastructure/Migrations`
3. Обнови БД: `dotnet ef database update`
4. Запусти: `dotnet run`

