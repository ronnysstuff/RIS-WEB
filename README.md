# RIS-WEB — Информационная система учёта заявок на повреждение кабельных линий

**Тема:** №14 — Информационная система учёта заявок на повреждение кабельных линий  
**Заказчик:** ООО «Лойд Фиш», Камчатский край  
**ФИО:** Филимонова Вероника Сергеевна  
**Группа:** ТРИС-3-23  
**Стек:** Vue 3 + ASP.NET Core + PostgreSQL  
**Статус темы:** на проверке

---

## Документация

- [Заявка на тему](docs/project-proposal.md)
- [Техническое задание](docs/lab-01-requirements.md)
- [Архитектура](docs/architecture.md)
- [Модель данных](docs/data-model.md)
- [API-контракт](docs/api-contract.md)
- [Матрица требований](docs/requirements-matrix.md)
- [Матрица ролей](docs/role-matrix.md)
- [Проверка критериев ЛР1 (сквозной сценарий)](docs/acceptance-check.md)
- [Известные дефекты](docs/known-defects.md)

Отчёты по лабораторным:

- [ЛР4 — Vue: компоненты и маршруты](docs/reports/lab-04.md)
- [ЛР5 — Форма и список в памяти](docs/reports/lab-05.md)
- [ЛР6 — Клиент API и mock](docs/reports/lab-06.md)
- [ЛР7 — Каркас ASP.NET Core Web API](docs/reports/lab-07.md)
- [ЛР8 — REST: заявки и валидация](docs/reports/lab-08.md)
- [ЛР9 — PostgreSQL и SQL](docs/reports/lab-09.md)
- [ЛР10 — EF Core и PostgreSQL](docs/reports/lab-10.md)
- [ЛР11 — Вход и права](docs/reports/lab-11.md)
- [ЛР12 — Сквозная сборка](docs/reports/lab-12.md)

---

## Структура репозитория

```text
RIS-WEB/
├── README.md
├── .gitignore
├── backend/          # ASP.NET Core Web API (EF Core + JWT)
├── frontend/         # Vue 3 + Vite
├── db/               # SQL-скрипты PostgreSQL (ЛР9)
│   ├── schema.sql
│   ├── seed.sql
│   └── queries.sql
└── docs/
    ├── api-collection/
    ├── reports/
    └── ...           # документы ЛР1–2, ЛР11–12
```

---

## Запуск клиента (frontend)

Требуется **Node.js LTS**.

```bash
cd frontend
npm install
npm run dev
```

Открыть адрес Vite, обычно: **http://localhost:5173**

Экраны приложения:

- `/` — список заявок
- `/new` — создание заявки
- `/login` — вход

---

## Запуск сервера (backend)

Требуется **.NET SDK 8 или новее** и запущенный **PostgreSQL**.

Секреты задаются локально через `dotnet user-secrets` (в Git не попадают):

```bash
cd backend
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=course_tickets;Username=veronica"
dotnet user-secrets set "Jwt:Key" "RIS-WEB-super-secret-key-for-lab11-2026-0123456789"
```

Запуск сервера:

```bash
cd backend
dotnet restore
dotnet run
```

Сервер работает на **http://localhost:5000**.

- Swagger (в Development): **http://localhost:5000/swagger**
- Проверка доступности процесса: **http://localhost:5000/health** (ответ `Healthy`)
- Сведения о приложении: **http://localhost:5000/info**

---

## База данных PostgreSQL (ЛР9–ЛР10)

Создание учебной БД и применение SQL-скриптов (для ЛР9):

```bash
createdb course_tickets
psql -d course_tickets -f db/schema.sql
psql -d course_tickets -f db/seed.sql
psql -d course_tickets -f db/queries.sql
```

Применение миграций EF Core (для ЛР10):

```bash
cd backend
dotnet ef database update
```

Пароль PostgreSQL в файлы репозитория не записывается: используется пароль, заданный локально при установке.

---

## Вход и права (ЛР11)

Вход выполняется по логину и паролю, сервер выдаёт **JWT-токен**:

`POST /api/auth/login`

Тело запроса:

```json
{ "login": "dispatcher_ivanova", "password": "Passw0rd!" }
```

Полученный токен передаётся в заголовке:

`Authorization: Bearer <token>`

Учебные учётные записи (пароль `Passw0rd!`; в БД хранится хэш пароля):

| Логин | Роль | Права |
|---|---|---|
| `dispatcher_ivanova` | `Dispatcher` | Создаёт заявки, назначает исполнителя, видит все заявки |
| `electrician_petrov` | `Electrician` | Видит и меняет статус только назначенных ему заявок |
| `electrician_sidorov` | `Electrician` | Видит и меняет статус только назначенных ему заявок |

Матрица ролей и разграничение `401 / 403`: [docs/role-matrix.md](docs/role-matrix.md).

---

## Маршруты API

Базовый URL: `http://localhost:5000`

| Метод и путь | Доступ | Назначение | Успех |
|---|---|---|---|
| `POST /api/auth/login` | без входа | Получить JWT-токен | `200` |
| `POST /api/tickets` | `Dispatcher` | Создать заявку | `201` |
| `GET /api/tickets` | `Dispatcher` / `Electrician` | Список (монтёр — только свои) | `200` |
| `GET /api/tickets/{id}` | `Dispatcher` / `Electrician` | Одна заявка | `200` / `404` |
| `PATCH /api/tickets/{id}/assignee` | `Dispatcher` | Назначить исполнителя | `200` / `404` |
| `PATCH /api/tickets/{id}/status` | `Electrician` | Сменить статус своей заявки | `200` / `403` / `404` / `409` |
| `GET /api/users` | `Dispatcher` | Список пользователей для назначения | `200` |

Допустимые статусы: `New`, `InProgress`, `Closed`, `Cancelled`.

- Коллекция запросов: `docs/api-collection/tickets.postman_collection.json`
- Описание контракта: [docs/api-contract.md](docs/api-contract.md)

---

## Проверка сквозного сценария (ЛР12)

Стенд: PostgreSQL (`course_tickets`), backend на `http://localhost:5000`, frontend на `http://localhost:5173`. В `frontend/.env` установлено `VITE_USE_MOCK=false`.

1. Войти как `dispatcher_ivanova` / `Passw0rd!`.
2. Создать заявку на `/new` → получает `id` и `number` (`CF-2026-XXXX`).
3. В списке `/` назначить электромонтёра (`electrician_petrov`) кнопкой «Назначить».
4. Выйти и войти как `electrician_petrov` / `Passw0rd!`.
5. Нажать «В работу» у назначенной заявки → статус `InProgress`.
6. Проверить один и тот же `id` в UI, в вкладке Network (F12) и в SQL:

```sql
SELECT id, number, title, status, assignee_user_id
FROM tickets
WHERE id = 8;
```

7. Перезапустить API (`Ctrl+C`, затем `dotnet run`) — заявка с тем же `id` остаётся в базе.

Пример проверенного результата: `id = 8`, `number = CF-2026-0008`, `status = InProgress`, `assignee_user_id = 2`.  
Подробности: [docs/acceptance-check.md](docs/acceptance-check.md) и [docs/reports/lab-12.md](docs/reports/lab-12.md).

---

## Ограничения и примечания

- `/health` проверяет только доступность процесса (liveness), а не создание заявки.
- Данные заявок сохраняются в PostgreSQL через EF Core и переживают перезапуск сервера.
- Пользовательский текст (включая `<script>...</script>`) выводится в Vue через `{{ }}`, без `v-html`.
- `DELETE` для заявок отсутствует; отмена выполняется сменой статуса на `Cancelled`.
- Известные ограничения UI и API перечислены в [docs/known-defects.md](docs/known-defects.md).