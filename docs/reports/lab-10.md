# ЛР10. EF Core: сервер пишет в базу

## Что реализовано

- Установлены пакеты `Microsoft.EntityFrameworkCore.Design`, `Npgsql.EntityFrameworkCore.PostgreSQL` и инструмент `dotnet-ef`.
- Строка подключения вынесена в `dotnet user-secrets` (ключ `ConnectionStrings:Default`), в Git пароль не хранится.
- Создан `AppDbContext` для таблиц `users`, `sites`, `tickets` (snake_case) с CHECK-ограничениями на статус/длины, внешними ключами и индексами `tickets_status_idx`, `tickets_site_id_idx`.
- `TicketService` переведён со списка в памяти на `AppDbContext` (async-методы `GetAllAsync`, `GetByIdAsync`, `CreateAsync`, `AssignAsync`, `ChangeStatusAsync`).
- В `Program.cs` зарегистрированы `AddDbContext<AppDbContext>(UseNpgsql(...))` и `AddScoped<ITicketService, TicketService>()`.
- Создана и применена миграция `InitialCreate` (`backend/Migrations/`).

## Рестарт-тест

1. Выполнен `POST /api/tickets` → получен **201**, создана заявка с `id = 5`, `number = CF-2026-0005`, `status = New`.
   В логе EF Core видно выполнение `INSERT INTO tickets ... RETURNING id;`.
2. Сервер остановлен (`Ctrl+C`) и снова запущен командой `dotnet run`.
3. Выполнен `GET /api/tickets/5` → **200**, поля записи совпадают.
4. Проверка в PostgreSQL:
   ```sql
   SELECT id, number, title, status
   FROM tickets
   WHERE id = 5;
   ```
   Строка присутствует в таблице `tickets` после перезапуска API.

## Проверка остальных маршрутов

- `GET /api/tickets` — список возвращается из PostgreSQL.
- `GET /api/tickets/{id}` — 200 для существующего id, 404 для несуществующего.
- `PATCH /api/tickets/{id}/assignee` — назначение исполнителя сохраняется в БД.
- `PATCH /api/tickets/{id}/status`:
  - `InProgress` без назначенного исполнителя → **409**;
  - после назначения и с заголовком `X-User-Id` → **200**, изменение сохраняется в БД.
- `DELETE` отсутствует.

## Секреты

Строка подключения хранится локально через `dotnet user-secrets`; пароля PostgreSQL в репозитории и `appsettings.json` нет.