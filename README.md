# IN4533-BT02 – EduHub mini

## 1. Thông tin sinh viên

- **Họ và tên:** Phan Thị Kim Ngân
- **MSSV:** 0024419280
- **Học phần:** Lập trình Back End (IN4533)
## 2. Giới thiệu

EduHub mini là bài tập xây dựng cơ sở dữ liệu PostgreSQL và REST API quản lý thành viên, khóa học và phiếu đăng ký khóa học.

## 3. Công nghệ sử dụng

- PostgreSQL
- pgAdmin 4
- ASP.NET Core Minimal API
- C#
- Npgsql

## 4. Cài đặt cơ sở dữ liệu

1. Cài đặt PostgreSQL.
2. Mở pgAdmin 4 và kết nối PostgreSQL.
3. Tạo database có tên eduhub.
4. Mở Query Tool của database eduhub.
5. Chạy lần lượt các tệp SQL:

   - sql/01-schema.sq`
   - sql/02-seed.sql
   - sql/03-queries.sql

## 5. Cách chạy API

1. Mở thư mục src/EduHubApi.
2. Cấu hình chuỗi kết nối PostgreSQL trong appsettings.json.
3. Mở Terminal tại thư mục src/EduHubApi.
4. Chạy lệnh:
   dotnet restore
   dotnet run

5. Mở địa chỉ API trên trình duyệt để kiểm tra.

## 6. Các API đã triển khai
### GET – Danh sách đăng ký khóa học
GET /api/v1/courses/{courseId}/registrations
Lấy danh sách thành viên đã đăng ký một khóa học.
### POST – Thêm đăng ký khóa học

POST /api/v1/courses/{courseId}/registrations

Request JSON:
{
  "memberId": 4
}
- 201 Created: Tạo đăng ký thành công.
- 404 Not Found: Không tìm thấy khóa học hoặc thành viên.
- 409 Conflict: Thành viên đã đăng ký khóa học.

## 7. Ảnh minh chứng

Ảnh chụp kết quả kiểm thử API được lưu trong thư mục docs/images.
