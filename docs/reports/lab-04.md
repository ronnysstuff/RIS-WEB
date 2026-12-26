# ЛР4. Vue: компоненты и маршруты

## Дерево файлов frontend/src

```text
frontend/src/
├── main.js
├── App.vue
├── router.js
├── ticketsStore.js
├── components/
│   ├── AppHeader.vue
│   └── TicketTable.vue
└── pages/
    ├── TicketList.vue
    ├── TicketNew.vue
    └── Login.vue
```

## Схема «AppHeader снаружи, router-view внутри»

```text
┌─────────────────────────────────────────────┐
│  App.vue                                    │
│  ┌───────────────────────────────────────┐  │
│  │  AppHeader  (router-link: /  /new  /login)
│  └───────────────────────────────────────┘  │
│  ┌───────────────────────────────────────┐  │
│  │  <router-view />                      │  │
│  │     сейчас один из экранов:           │  │
│  │     • TicketList   путь /             │  │
│  │     • TicketNew    путь /new          │  │
│  │     • Login        путь /login        │  │
│  └───────────────────────────────────────┘  │
└─────────────────────────────────────────────┘
```

Шапка `AppHeader` находится снаружи `router-view` и не копируется в три страницы.

## Проверка адресов

- `/` — список заявок (`TicketList`)
- `/new` — создание заявки (`TicketNew`)
- `/login` — вход (`Login`)

Все три адреса проверены ручным вводом в адресной строке браузера.

## Данные

Таблица получает массив через `props` (`<TicketTable :items="items" />`), источник — `src/ticketsStore.js`. Собственного массива внутри таблицы нет.


