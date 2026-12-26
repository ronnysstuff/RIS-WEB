# ЛР7. ASP.NET Core: каркас Web API

## Что реализовано

- В корне репозитория создан проект `backend/` (ASP.NET Core Web API).
- Сервер слушает `http://localhost:5000`.
- Swagger доступен в Development: `http://localhost:5000/swagger`.
- Служебные адреса:
  - `GET /health` → 200, `Healthy` (liveness, без полей заявки);
  - `GET /info` → JSON: имя приложения, среда `Development`, версия `ЛР7`.
- Созданы слои: `Controllers/`, `Services/`, `Models/`, `Data/`.
- В `Program.cs` сервис зарегистрирован через DI:
  `builder.Services.AddSingleton<ITicketService, TicketService>();`
  Контроллер `TicketsController` получает `ITicketService` через конструктор (без `new`).
- `bin/` и `obj/` исключены в `.gitignore`.

## Чеклист: /health ≠ создание заявки

| Утверждение | Да/Нет |
|---|---|
| `GET /health` возвращает 200 без тела заявки | Да |
| `/health` не принимает `title`, `siteId`, `description` | Да |
| Успешный `/health` не доказывает работу `POST /api/tickets` | Да |
| Создание главного объекта относится к ЛР8 | Да |
| README прямо объясняет это различие | Да |
| Swagger и `/health` проверены отдельно | Да |

## Примечание про DI

Сервис зарегистрирован через DI, чтобы контроллер не создавал реализацию через `new`.  
Позже вместо списка в памяти можно будет подставить работу с PostgreSQL без переписывания контроллера.