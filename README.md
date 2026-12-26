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

