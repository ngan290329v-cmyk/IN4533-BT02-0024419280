# EduHub mini – API Testing

## 1. Xem danh sách đăng ký của khóa học

**Chức năng:** Lấy danh sách thành viên đã đăng ký khóa học có ID = 2.


curl.exe -i http://localhost:5000/api/v1/courses/2/registrations 
**Mã trạng thái dự kiến:** 200 OK


## 2. Tạo đăng ký khóa học

**Chức năng:** Thành viên có ID = 3 đăng ký khóa học có ID = 2.

curl.exe -i -X POST http://localhost:5000/api/v1/courses/2/registrations -H "Content-Type: application/json" -d "{\"memberId\":3}"
**Mã trạng thái dự kiến:**
- 201 Created – Tạo đăng ký thành công.
- 409 Conflict – Thành viên đã đăng ký khóa học này.
- 404 Not Found – Không tìm thấy thành viên hoặc khóa học.
## 3. Xác nhận đăng ký

**Chức năng:** Xác nhận phiếu đăng ký có ID = 1.
curl.exe -i -X PATCH http://localhost:5000/api/v1/registrations/1 -H "Content-Type: application/json" -d "{\"status\":\"confirmed\"}"

**Mã trạng thái dự kiến:**
- 200 OK – Xác nhận thành công.
- 404 Not Found – Không tìm thấy phiếu đăng ký.
- 409 Conflict`– Trạng thái không thể cập nhật.

## 4. Hủy đăng ký

**Chức năng:** Hủy phiếu đăng ký có ID = 1.
curl.exe -i -X PATCH http://localhost:5000/api/v1/registrations/1 -H "Content-Type: application/json" -d "{\"status\":\"cancelled\"}"
**Mã trạng thái dự kiến:**
- 200 OK – Hủy thành công.
- 404 Not Found – Không tìm thấy phiếu đăng ký.
- 409 Conflict – Không thể hủy phiếu đăng ký.
