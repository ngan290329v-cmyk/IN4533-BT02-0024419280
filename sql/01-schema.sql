-- File: sql/01-schema.sql
--Tạo 3 bản 
-- Bang thanh vien
CREATE TABLE members (
    id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    full_name VARCHAR(100) NOT NULL,
    email VARCHAR(150) NOT NULL UNIQUE
);

-- Bang khoa hoc
CREATE TABLE courses (
    id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    title VARCHAR(200) NOT NULL,
    capacity INT NOT NULL CHECK (capacity > 0)
);

-- Bang dang ky khoa hoc
CREATE TABLE registrations (
    id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    member_id INT NOT NULL REFERENCES members(id),
    course_id INT NOT NULL REFERENCES courses(id),
    status VARCHAR(20) NOT NULL DEFAULT 'pending',
    CONSTRAINT chk_registration_status
        CHECK (status IN ('pending', 'confirmed', 'cancelled')),
    CONSTRAINT uq_member_course
        UNIQUE (member_id, course_id)
);
