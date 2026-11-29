# EduHub mini – REST API Design

## 1. Danh sách API

- chức năng Xem đăng ký của khóa họ, Method GET, URI /api/v1/courses/{courseId}/registrations, Mã thành công 200 OK, Mã lỗi 404 Not Found
- Chức năng tạo đăng ký khóa học,  Method POST, URI /api/v1/courses/{courseId}/registrations, Mã thành công 201 Created, Mã lỗi 400 Bad Request, 404 Not Found, 409 Conflict
- Chức năng Xác nhận đăng ký, Method PATCH, URI /api/v1/registrations/{id}. Mã thành công 200 OK, Mã lỗi 404 Not Found, 409 Conflict
- Chức năng hủy đăng kí, Method PATCH, URI /api/v1/registrations/{id}, Mã thành công 200 OK, Mã lỗi 404 Not Found, 409 Conflict
## 2. Quy ước

- API sử dụng JSON để trao đổi dữ liệu.
- URI sử dụng danh từ, không sử dụng động từ.
- Mỗi thành viên chỉ được đăng ký cùng một khóa học một lần.
- Trạng thái đăng ký gồm: pending, confirmed, cancelled.
- Khi tạo đăng ký, trạng thái mặc định là pending.
- Xác nhận đăng ký: cập nhật trạng thái thành confirmed.
- Hủy đăng ký: cập nhật trạng thái thành cancelled.

## 3. Tạo đăng ký khóa học

### Request

POST /api/v1/courses/2/registrations

Content-Type: application/json
{
  "memberId": 3
}

### Response thành công

HTTP 201 Created

{
  "id": 7,
  "memberId": 3,
  "courseId": 2,
  "status": "pending"
}


### Response lỗi – đăng ký trùng

HTTP 409 Conflict

Content-Type: application/problem+json
{
  "type": "about:blank",
  "title": "Conflict",
  "status": 409,
  "detail": "Member has already registered for this course."
}


## 4. Xác nhận đăng ký

### Request

PATCH /api/v1/registrations/7

{
  "status": "confirmed"
}

### Response

HTTP 200 OK

{
  "id": 7,
  "memberId": 3,
  "courseId": 2,
  "status": "confirmed"
}


## 5. Hủy đăng ký

### Request

PATCH /api/v1/registrations/7
{
  "status": "cancelled"
}

### Response

HTTP 200 OK
{
  "id": 7,
  "memberId": 3,
  "courseId": 2,
  "status": "cancelled"
}
