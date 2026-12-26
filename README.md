Тема: Информационная система учёта заявок на повреждение кабельных линий (№14)  
Заказчик: ООО «Лойд Фиш», Камчатский край  
ФИО: Филимонова Вероника Сергеевна  
Группа: ТРИС-3-23  
Стек: Vue 3 + ASP.NET Core + PostgreSQL  
Статус темы: на проверке

## Документы
- [Заявка на тему](docs/project-proposal.md)
- [ТЗ](docs/lab-01-requirements.md)
- [Архитектура](docs/architecture.md)
- [Модель данных](docs/data-model.md)
- [API-контракт](docs/api-contract.md)
- [Матрица требований](docs/requirements-matrix.md)


## Запуск клиента (frontend)

Нужен Node.js LTS.

```bash
cd frontend
npm install
npm run dev
>
## Запуск сервера (backend)

Нужен .NET SDK (8 или новее).

```bash
cd backend
dotnet restore
dotnet run

API: http://localhost:5000

Swagger: http://localhost:5000/swagger

Проверка доступности: http://localhost:5000/health (ответ Healthy)

Сведения о приложении: http://localhost:5000/info

## Маршруты заявок (ЛР8)

Базовый URL: `http://localhost:5000`

- `POST /api/tickets` — создать заявку (201)
- `GET /api/tickets` — список (200, пустой = `[]`)
- `GET /api/tickets/{id}` — одна заявка (200 / 404)
- `PATCH /api/tickets/{id}/assignee` — назначить исполнителя (200 / 404)
- `PATCH /api/tickets/{id}/status` — сменить статус (200 / 404 / 409)

Статусы: `New`, `InProgress`, `Closed`, `Cancelled`.

Проверка: Swagger — `http://localhost:5000/swagger`.
Коллекция запросов: `docs/api-collection/tickets.postman_collection.json`
(импортировать в Postman/Insomnia, базовый URL уже `http://localhost:5000`).

## База данных PostgreSQL (ЛР9)

Требуется установленный PostgreSQL.

Создание учебной БД и применение скриптов:

```bash
createdb course_tickets
psql -d course_tickets -f db/schema.sql
psql -d course_tickets -f db/seed.sql
psql -d course_tickets -f db/queries.sql