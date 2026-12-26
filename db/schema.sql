-- Учебная схема для темы №14: заявки на повреждение кабеля (ООО «Лойд Фиш»)
-- Скрипт можно запускать повторно: сначала удаляются только наши учебные таблицы.

DROP TABLE IF EXISTS tickets CASCADE;
DROP TABLE IF EXISTS sites CASCADE;
DROP TABLE IF EXISTS users CASCADE;

CREATE TABLE users (
    id            integer PRIMARY KEY,
    login         text NOT NULL UNIQUE,
    role          text NOT NULL CHECK (role IN ('Диспетчер', 'Электромонтёр')),
    password_hash text
);

CREATE TABLE sites (
    id          integer PRIMARY KEY,
    name        text NOT NULL,
    address     text
);

CREATE TABLE tickets (
    id                  integer PRIMARY KEY,
    number              text NOT NULL UNIQUE,
    title               text NOT NULL CHECK (char_length(title) BETWEEN 5 AND 80),
    description         text NOT NULL CHECK (char_length(description) BETWEEN 10 AND 500),
    site_id             integer NOT NULL REFERENCES sites (id),
    status              text NOT NULL CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled')),
    created_at          timestamptz NOT NULL DEFAULT now(),
    created_by_user_id  integer NOT NULL REFERENCES users (id),
    assignee_user_id    integer NULL REFERENCES users (id)
);

-- Индекс ускоряет фильтрацию списка заявок по статусу: WHERE status = 'New'
CREATE INDEX tickets_status_idx ON tickets (status);

-- Индекс ускоряет JOIN с sites и фильтрацию по участку: WHERE site_id = ...
CREATE INDEX tickets_site_id_idx ON tickets (site_id);