# ЛР12. Сквозная сборка

Проект: **Информационная система учёта заявок на повреждение кабельных линий (№14)**  
Заказчик: ООО «Лойд Фиш», Камчатский край

## Стенд

- PostgreSQL: база `course_tickets`, миграции EF Core применены (`dotnet ef database update`).
- Backend: ASP.NET Core на `http://localhost:5000`.
- Frontend: Vue 3 + Vite на `http://localhost:5173`.
- Mock отключён: `VITE_USE_MOCK=false` в `frontend/.env`.

## Сквозной сценарий

1. Вход диспетчера `dispatcher_ivanova` / `Passw0rd!`.
2. Создание заявки через UI `/new` → `id = 8`, `number = CF-2026-0008`.
3. Назначение электромонтёра `electrician_petrov` (id 2) в списке.
4. Вход электромонтёра `electrician_petrov` / `Passw0rd!`.
5. Перевод своей заявки в `InProgress`.
6. Один `id = 8` проверен в UI, Network и SQL.
7. После перезапуска API запись с `id = 8` осталась в базе.

## Доказательства

- UI: строка `CF-2026-0008`, статус `InProgress`, исполнитель `2`.
- Network: `POST /api/tickets` → 201 (`id: 8`); `PATCH /api/tickets/8/assignee` → 200; `PATCH /api/tickets/8/status` → 200.
- SQL:
  ```sql
  SELECT id, number, title, status, assignee_user_id
  FROM tickets
  WHERE id = 8;