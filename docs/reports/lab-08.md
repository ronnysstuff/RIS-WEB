# ЛР8. REST: создание, чтение, назначение и статус

## Что реализовано

- DTO для создания (`CreateTicketRequest`), назначения, смены статуса и ответа (`TicketResponse`).
- В `TicketService` — список в памяти, счётчик `id`, генерация `number` вида `CF-2026-0001`.
- Маршруты:
  - `POST /api/tickets` → 201, возвращает `id`, `number`, `status: New`, `assigneeUserId: null`;
  - `GET /api/tickets` → 200, пустой список — `[]`;
  - `GET /api/tickets/{id}` → 200 / 404;
  - `PATCH /api/tickets/{id}/assignee` → 200 / 404;
  - `PATCH /api/tickets/{id}/status` → 200 / 404 / 409.
- Валидация: `title` 5–80, `description` 10–500, `siteId` > 0 → 400.
- Правило: `InProgress` без назначенного исполнителя → 409.
- DELETE отсутствует; четыре статуса: `New`, `InProgress`, `Closed`, `Cancelled`.
- Неожиданное исключение: сервер пишет строку в лог, клиент получает безопасный ProblemDetails (без stack trace).

## Коллекция запросов

Файл: `docs/api-collection/tickets.postman_collection.json`.

Содержит проверки: 201, 400, 404, 409, успешное назначение и смену статуса.

## Лог неожиданного сбоя

Временно вызывалось исключение в `TicketService.Create`, лог содержал строку:
