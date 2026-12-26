-- 1. Фильтр по статусу и сортировка по дате создания (новые сверху)
SELECT number, title, status, created_at
FROM tickets
WHERE status = 'New'
ORDER BY created_at DESC;

-- 2. JOIN: показать название участка сети, а не только site_id
SELECT t.number, t.title, s.name AS site_name, t.status
FROM tickets AS t
JOIN sites AS s ON s.id = t.site_id
ORDER BY t.created_at DESC;

-- 3. GROUP BY: сколько заявок в каждом статусе
SELECT status, COUNT(*) AS count
FROM tickets
GROUP BY status
ORDER BY status;