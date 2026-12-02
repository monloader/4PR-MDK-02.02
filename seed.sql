INSERT INTO departments (name) VALUES ('IT'), ('Отдел кадров'), ('Продажи');
INSERT INTO roles (name) VALUES ('Администратор'), ('Пользователь'), ('Менеджер');
INSERT INTO ticket_priorities (name) VALUES ('Low'), ('Normal'), ('High'), ('Critical');
INSERT INTO ticket_statuses (name) VALUES ('New'), ('InProgress'), ('Resolved'), ('Closed'), ('Cancelled');

INSERT INTO employees (fio, role, department, is_deleted) VALUES ('Савельев Савелий', 1, 1, FALSE), ('Ушаков Анатолий', 2, 2, FALSE), ('Сергеев Сергей', 3, 3, FALSE);
INSERT INTO equipment (inventory_number, name, department, is_deleted) VALUES ('INV-001', 'Ноутбук Dell', 1, FALSE), ('INV-002', 'Принтер HP', 2, FALSE);

INSERT INTO tickets (author, equipment, title, description, priority, status, created_at, performer) VALUES 
(1, 1, 'Не включается ноутбук', 'При нажатии кнопки питания нет реакции', 3, 1, NOW() - INTERVAL '1 hour', NULL),
(2, 2, 'Замятие бумаги в принтере', 'Бумага застряла в месте подачи', 2, 2, NOW() - INTERVAL '2 hours', 1),
(3, 1, 'Не работает Wi-Fi', 'Нет подключения к корпоративной сети', 4, 3, NOW() - INTERVAL '3 hours', 1),
(1, 2, 'Закончилась краска', 'Требуется замена картриджа', 1, 4, NOW() - INTERVAL '5 days', 2),
(2, NULL, 'Ошибка в 1С', 'Вылетает при проведении документа', 2, 5, NOW() - INTERVAL '1 day', NULL);

INSERT INTO ticket_status_history (ticket, first_status, last_status, date_changed, author_change) VALUES 
(2, 1, 2, NOW() - INTERVAL '1 hour', 1),
(3, 1, 2, NOW() - INTERVAL '2 hours', 1),
(3, 2, 3, NOW() - INTERVAL '1 hour', 1),
(4, 1, 2, NOW() - INTERVAL '4 days 23 hours', 2),
(4, 2, 3, NOW() - INTERVAL '4 days 18 hours', 2),
(4, 3, 4, NOW() - INTERVAL '4 days 12 hours', 2),
(5, 1, 5, NOW() - INTERVAL '23 hours', 2);
INSERT INTO comments (ticket, author, comment, date_create) VALUES (2, 1, 'Взял в работу, смотрю', NOW() - INTERVAL '1 hour');