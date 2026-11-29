-- Cau (a): Lay ho ten thanh vien va ten khoa hoc
-- cua cac phieu dang ky da confirmed, sap xep theo ho ten.
SELECT
    m.full_name,
    c.title AS course_name
FROM registrations r
JOIN members m ON r.member_id = m.id
JOIN courses c ON r.course_id = c.id
WHERE r.status = 'confirmed'
ORDER BY m.full_name ASC;


-- Cau (b): Dem so phieu dang ky cua tung khoa hoc,
-- ke ca khoa hoc chua co phieu dang ky nao.
SELECT
    c.title,
    COUNT(r.id) AS so_dang_ky
FROM courses c
LEFT JOIN registrations r ON r.course_id = c.id
GROUP BY c.id, c.title
ORDER BY c.id;


-- Cau (c): Tim cac thanh vien chua dang ky khoa hoc nao.
SELECT
    m.id,
    m.full_name,
    m.email
FROM members m
WHERE NOT EXISTS (
    SELECT 1
    FROM registrations r
    WHERE r.member_id = m.id
);