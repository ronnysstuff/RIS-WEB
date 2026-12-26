# Пояснительная записка курсовой работы

| Поле | Значение |
|---|---|
| Дисциплина | Б1.В.ДЭ.01.02.02 · РИС и Web |
| Студент / группа | Филимонова Вероника Сергеевна / ТРИС-3-23 |
| Тема | №14 — Информационная система учёта заявок на повреждение кабельных линий |
| Заказчик | ООО «Лойд Фиш», Камчатский край |
| Руководитель | martitrofan |
| Год | 2026/2027 |

## 1. Анализ и требования

Предметная область — учёт заявок на повреждение кабельных линий на рыбоперерабатывающем предприятии ООО «Лойд Фиш». Процесс требует фиксации повреждения, назначения электромонтёра и отслеживания статуса до устранения.

Роли MVP: **диспетчер сетей** (`Диспетчер`, создаёт заявку и назначает исполнителя) и **электромонтёр** (`Электромонтёр`, видит и меняет статус только своих заявок).

Граница MVP: создание, список, назначение, смена статусов `New`, `InProgress`, `Closed`, `Cancelled`, JWT-вход, PostgreSQL. В запас под ВКР вынесены интеграции со SCADA, аналитика простоя, карта, мобильное приложение.

Артефакты: [project-proposal.md](project-proposal.md), [lab-01-requirements.md](lab-01-requirements.md).

## 2. Проектирование и архитектура

Три узла: **Vue 3 (:5173) → ASP.NET Core (:5000) → PostgreSQL (:5432)**. Прямого подключения браузера к БД нет.

ER: `tickets`, `sites`, `users`; PK/FK, CHECK статусов, nullable `assignee_user_id`. Название участка хранится в `sites` (3НФ), в `tickets` — только `site_id`.

REST: `POST/GET /api/tickets`, `GET /api/tickets/{id}`, `PATCH /api/tickets/{id}/assignee`, `PATCH /api/tickets/{id}/status`.

Артефакты: [architecture.md](architecture.md), [data-model.md](data-model.md), [api-contract.md](api-contract.md).

## 3. Клиентская часть (UI)

Стек: Vue 3 + Vite, JavaScript, `vue-router`. Экраны: `/` (список), `/new` (создание), `/login` (вход). Валидация: тема 5–80, описание 10–500, `siteId > 0`. Состояния `loading / empty / data / error`.

Семантика: `<main>`, `<form>`, `<label>`, `<table>`, `:key="item.id"`. Пользовательский текст выводится через `{{ }}`.

Артефакты: `frontend/src/`.

## 4. Сервер и программный интерфейс (API)

Контроллеры `TicketsController`, `AuthController`, `UsersController`; DTO в `backend/Dtos/`; тонкий контроллер + сервис `TicketService`. Коды `200 / 201 / 400 / 404 / 409`; два разных PATCH.

Артефакты: `backend/`, коллекция `docs/api-collection/tickets.postman_collection.json`.

## 5. База данных

PostgreSQL, база `course_tickets`. 3НФ по `sites`, CHECK статусов. EF Core, миграции в `backend/Migrations/`. После рестарта API записи сохраняются.

Артефакты: `db/` (`schema.sql`, `seed.sql`, `queries.sql`), `backend/Migrations/`.

## 6. Безопасность и тестирование

JWT (`POST /api/auth/login`), роли и проверка владельца. Без входа `POST /api/tickets` → `401`; чужая заявка/недостаточная роль → `403`. Пароли хранятся как хэш `PasswordHasher<User>`. XSS: описание выводится через `{{ item.description }}` без `v-html`.

Артефакты: [role-matrix.md](role-matrix.md), [acceptance-check.md](acceptance-check.md), [known-defects.md](known-defects.md).

## 7. Поставка и вывод

README описывает локальный запуск: PostgreSQL, миграции `dotnet ef database update`, `dotnet run`, `npm install && npm run dev`, порты 5173/5000, учебные учётки. Секреты задаются через `dotnet user-secrets` и в Git не попадают.

Выполнены три критерия ЛР1, вход и права, хранение в PostgreSQL. Известные ограничения и запас под ВКР зафиксированы в [known-defects.md](known-defects.md) и [project-proposal.md](project-proposal.md).

## Приложение А. Таблица трассировки

| Критерий ЛР1 | Где в UI | Запрос API | Где в БД |
|---|---|---|---|
| 1. Создать | `/new` → «Создать» | `POST /api/tickets` | `tickets` (`id = 8`, `CF-2026-0008`, `status = New`) |
| 2. Назначить | `/` → выбрать `петров` → «Назначить» | `PATCH /api/tickets/8/assignee` | `tickets.assignee_user_id = 2` |
| 3. В работу | `/` под `петров` → «В работу» | `PATCH /api/tickets/8/status` | `tickets.status = InProgress` |

## Приложение Б. Словарь темы

| Термин курса | В моём проекте |
|---|---|
| Ticket | заявка на повреждение кабеля |
| Site | участок сети (справочник) |
| User | диспетчер сетей / электромонтёр |
| Status | New, InProgress, Closed, Cancelled |