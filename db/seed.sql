INSERT INTO users (id, login, role) VALUES
    (1, 'иванова', 'Диспетчер'),
    (2, 'петров', 'Электромонтёр'),
    (3, 'сидоров', 'Электромонтёр');

INSERT INTO sites (id, name, address) VALUES
    (1, 'Склад готовой продукции', 'Камчатский край, промзона, корпус 1'),
    (2, 'Цех №2 (переработка)', 'Камчатский край, промзона, корпус 2'),
    (3, 'Причал разгрузки', 'Камчатский край, порт, причал 3');

INSERT INTO tickets (id, number, title, description, site_id, status, created_at, created_by_user_id, assignee_user_id) VALUES
    (1, 'CF-2026-0001', 'Повреждение кабеля в цехе №2', 'Обрыв линии, нет питания на складе', 2, 'New', now() - interval '3 hours', 1, NULL),
    (2, 'CF-2026-0002', 'Обрыв линии на складе', 'Проверить кабельный ввод у ворот', 1, 'InProgress', now() - interval '2 days', 1, 2),
    (3, 'CF-2026-0003', 'Повреждение силового кабеля у причала', 'Кабель повреждён при разгрузке судна', 3, 'Closed', now() - interval '5 days', 1, 2),
    (4, 'CF-2026-0004', 'Ложное срабатывание датчика изоляции', 'Датчик сработал без фактического повреждения', 2, 'Cancelled', now() - interval '7 days', 1, NULL);

-- Сдвигаем счётчик id, чтобы следующий POST через EF Core получил id = 5
SELECT setval(
    pg_get_serial_sequence('tickets', 'id'),
    COALESCE((SELECT MAX(id) FROM tickets), 1)
);