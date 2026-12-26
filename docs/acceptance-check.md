# Проверка трёх критериев ЛР1 (сквозной сценарий)

Один и тот же `id = 8` проверяется в UI, Network и SQL.

| Критерий ЛР1 | Шаг | Что ждали | Где смотреть |
|---|---|---|---|
| 1. Создать заявку | Диспетчер `dispatcher_ivanova` входит, на `/new` заполняет поля и жмёт «Создать» | `201`, `status: New`, `number: CF-2026-0008` | UI: строка `CF-2026-0008`; Network: `POST /api/tickets` → 201, `id: 8`; SQL: `SELECT ... WHERE id = 8` |
| 2. Назначить исполнителя | На `/` диспетчер выбирает `electrician_petrov` и жмёт «Назначить» | `200`, `assignee_user_id = 2` | Network: `PATCH /api/tickets/8/assignee` → 200; SQL: `assignee_user_id = 2` |
| 3. Взять в работу | Электромонтёр `electrician_petrov` входит и жмёт «В работу» | `200`, `status = InProgress` | Network: `PATCH /api/tickets/8/status` → 200; SQL: `status = 'InProgress'` |

После перезапуска API (`Ctrl+C`, затем `dotnet run`) запись с `id = 8` остаётся в базе.