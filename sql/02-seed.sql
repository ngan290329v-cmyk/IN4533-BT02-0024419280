-- File: sql/02-seed.sql
-- Them du lieu mau cho EduHub mini

-- Them 4 thanh vien
INSERT INTO members (full_name, email) VALUES
('Nguyen Van An', 'an@gmail.com'),
('Tran Thi Binh', 'binh@gmail.com'),
('Le Van Cuong', 'cuong@gmail.com'),
('Pham Thi Dung', 'dung@gmail.com');

-- Them 3 khoa hoc
INSERT INTO courses (title, capacity) VALUES
('Lap trinh C# co ban', 30),
('Co so du lieu PostgreSQL', 25),
('Phat trien Web API', 20);

-- Them 6 phieu dang ky
-- Member 4 (Pham Thi Dung) chua dang ky khoa hoc nao
INSERT INTO registrations (member_id, course_id, status) VALUES
(1, 1, 'confirmed'),
(1, 2, 'pending'),
(2, 1, 'cancelled'),
(2, 3, 'confirmed'),
(3, 2, 'pending'),
(3, 3, 'confirmed');
