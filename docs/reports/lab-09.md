# ЛР9. PostgreSQL и SQL

## Схема

Файл `db/schema.sql` содержит таблицы:
- `users` — пользователи (диспетчер, электромонтёры);
- `sites` — справочник участков сети;
- `tickets` — заявки на повреждение кабеля.

Внешние ключи: `tickets.site_id → sites.id`, `tickets.created_by_user_id → users.id`, `tickets.assignee_user_id → users.id` (nullable).

Ограничение статусов:
`CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled'))`.

Индексы:
- `tickets_status_idx` — ускоряет фильтр по статусу (`WHERE status = 'New'`);
- `tickets_site_id_idx` — ускоряет JOIN со справочником и фильтр по участку.

## Учебные данные (seed.sql)

3 пользователя, 3 участка сети, 4 заявки — по одной в каждом статусе: `New`, `InProgress`, `Closed`, `Cancelled`.

## Результаты запросов (queries.sql)

1. **Фильтр и сортировка** (`status = 'New'`, `ORDER BY created_at DESC`) — выводит заявку `CF-2026-0001`.
2. **JOIN** — выводит номер, тему, название участка (`site_name`) и статус.
3. **GROUP BY** — выводит количество заявок по каждому статусу (по 1 в каждом).

## Проверка CHECK

Попытка вставить заявку со статусом `Done` завершилась ошибкой PostgreSQL по ограничению `CHECK`, строка не добавилась. Ошибочная вставка в `seed.sql` не включена.

## Примечание

Пароль PostgreSQL в репозитории не хранится. Данные в базе сохраняются между перезапусками сервера/psql.