# Матрица трассировки требований

| Требование ЛР1 | Поле или сущность | Запрос | Критерий |
|---|---|---|---|
| Создать заявку | `CableFaultTicket`, `title`, `siteId`, `description` | `POST /api/tickets` | 1 |
| Назначить исполнителя | `assigneeUserId` | `PATCH /api/tickets/{id}/assignee` | 2 |
| Перевести в работу | `status` → `InProgress` | `PATCH /api/tickets/{id}/status` | 3 |
| Справочник участков сети | `NetworkSite` | `GET /api/sites` | — |
| Отмена заявки | `status` → `Cancelled` | `PATCH /api/tickets/{id}/status` | — |
| Просмотр списка | `CableFaultTicket` | `GET /api/tickets` | — |