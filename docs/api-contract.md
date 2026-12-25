# Контракт REST API

## Общие правила
- Все ответы в JSON.
- Статусы только: `New`, `InProgress`, `Closed`, `Cancelled`.
- Отмена — это `Cancelled`, а не удаление строки (DELETE отсутствует).
- Клиент не присылает при создании `id`, `number`, `status`, `assigneeUserId` — их определяет сервер.

## Таблица эндпоинтов

| Метод и путь | Тело запроса | Успех | Возможная ошибка |
|---|---|---|---|
| `GET /api/tickets` | — | 200, массив или `[]` | — |
| `GET /api/tickets/{id}` | — | 200, объект | 404 |
| `POST /api/tickets` | `title`, `siteId`, `description` | 201, `id`, `number`, `status: New` | 400 |
| `PATCH /api/tickets/{id}/assignee` | `assigneeUserId` | 200 | 404 |
| `PATCH /api/tickets/{id}/status` | `status` | 200 | 404, 409 |
| `GET /api/sites` | — | 200, массив участков | — |

## Примеры JSON

### POST /api/tickets — создание
Запрос:
```json
{
  "title": "Повреждение кабеля в цехе №2",
  "siteId": 3,
  "description": "Обрыв линии, нет питания на складе"
}
{
  "id": 101,
  "number": "CF-2026-0101",
  "title": "Повреждение кабеля в цехе №2",
  "description": "Обрыв линии, нет питания на складе",
  "status": "New",
  "siteId": 3,
  "createdByUserId": 1,
  "assigneeUserId": null
}