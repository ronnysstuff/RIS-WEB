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

Отчёты по лабораторным:

- [ЛР4 — Vue: компоненты и маршруты](docs/reports/lab-04.md)
- [ЛР5 — Форма и список в памяти](docs/reports/lab-05.md)
- [ЛР6 — Клиент API и mock](docs/reports/lab-06.md)
- [ЛР7 — Каркас ASP.NET Core Web API](docs/reports/lab-07.md)
- [ЛР8 — REST: заявки и валидация](docs/reports/lab-08.md)
- [ЛР9 — PostgreSQL и SQL](docs/reports/lab-09.md)

---

## Структура репозитория

```text
RIS-WEB/
├── README.md
├── .gitignore
├── backend/          # ASP.NET Core Web API
├── frontend/         # Vue 3 + Vite
├── db/               # SQL-скрипты PostgreSQL (ЛР9)
│   ├── schema.sql
│   ├── seed.sql
│   └── queries.sql
└── docs/
    ├── api-collection/
    ├── reports/
    └── ...           # документы ЛР1–2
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

Требуется **.NET SDK 8 или новее**.

```bash
cd backend
dotnet restore
dotnet run
```

Сервер работает на **http://localhost:5000**.

- Swagger: http://localhost:5000/swagger
- Проверка доступности: http://localhost:5000/health (ответ `Healthy`)
- Сведения о приложении: http://localhost:5000/info

---

## Маршруты заявок (ЛР8)

Базовый URL: `http://localhost:5000`

| Метод и путь | Назначение | Успех |
|---|---|---|
| `POST /api/tickets` | Создать заявку | `201` |
| `GET /api/tickets` | Список заявок | `200` (`[]`, если пусто) |
| `GET /api/tickets/{id}` | Одна заявка | `200` / `404` |
| `PATCH /api/tickets/{id}/assignee` | Назначить исполнителя | `200` / `404` |
| `PATCH /api/tickets/{id}/status` | Сменить статус | `200` / `404` / `409` |

Допустимые статусы: `New`, `InProgress`, `Closed`, `Cancelled`.

- Коллекция запросов: `docs/api-collection/tickets.postman_collection.json`
- Импортировать в Postman / Insomnia; переменная `baseUrl` уже равна `http://localhost:5000`.

**Ограничения текущего этапа:**

- данные заявок в backend пока хранятся в памяти и пропадают после перезапуска сервера;
- `/health` проверяет только доступность процесса (liveness), а не создание заявки;
- подключение backend к PostgreSQL через Entity Framework — в ЛР10.

---

## База данных PostgreSQL (ЛР9)

Требуется установленный **PostgreSQL**.

Создание учебной базы и применение скриптов:

```bash
createdb course_tickets
psql -d course_tickets -f db/schema.sql
psql -d course_tickets -f db/seed.sql
psql -d course_tickets -f db/queries.sql
```

С