using Npgsql;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// API GET: Lấy danh sách đăng ký khóa học
app.MapGet("/api/v1/courses/{courseId}/registrations",
    async (int courseId, IConfiguration config) =>
    {
        string connectionString =
            config.GetConnectionString("DefaultConnection")!;

        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync();

        // Kiểm tra khóa học có tồn tại không
        var checkSql = "SELECT COUNT(*) FROM courses WHERE id = @id";

        await using var checkCmd = new NpgsqlCommand(checkSql, conn);
        checkCmd.Parameters.AddWithValue("id", courseId);

        var count = (long)await checkCmd.ExecuteScalarAsync();

        if (count == 0)
        {
            return Results.NotFound(new
            {
                message = "Khong tim thay khoa hoc"
            });
        }

        // Truy vấn danh sách đăng ký
        var sql = @"
        SELECT
            r.id,
            r.member_id,
            m.full_name,
            r.course_id,
            c.title,
            r.status
        FROM registrations r
        JOIN members m ON r.member_id = m.id
        JOIN courses c ON r.course_id = c.id
        WHERE r.course_id = @courseId
        ORDER BY r.id;
    ";

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("courseId", courseId);

        var registrations = new List<object>();

        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            registrations.Add(new
            {
                id = reader.GetInt32(0),
                memberId = reader.GetInt32(1),
                memberName = reader.GetString(2),
                courseId = reader.GetInt32(3),
                courseName = reader.GetString(4),
                status = reader.GetString(5)
            });
        }

        return Results.Ok(registrations);
    });

// API POST: Thêm đăng ký khóa học
app.MapPost("/api/v1/courses/{courseId}/registrations",
    async (int courseId, CreateRegistrationRequest request, IConfiguration config) =>
    {
        string connectionString =
            config.GetConnectionString("DefaultConnection")!;

        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync();

        // Kiểm tra khóa học tồn tại
        var checkCourse = new NpgsqlCommand(
            "SELECT COUNT(*) FROM courses WHERE id = @id", conn);

        checkCourse.Parameters.AddWithValue("id", courseId);

        var courseExists = (long)await checkCourse.ExecuteScalarAsync();

        if (courseExists == 0)
        {
            return Results.NotFound(new
            {
                message = "Khong tim thay khoa hoc"
            });
        }

        // Kiểm tra thành viên tồn tại
        var checkMember = new NpgsqlCommand(
            "SELECT COUNT(*) FROM members WHERE id = @id", conn);

        checkMember.Parameters.AddWithValue("id", request.MemberId);

        var memberExists = (long)await checkMember.ExecuteScalarAsync();

        if (memberExists == 0)
        {
            return Results.NotFound(new
            {
                message = "Khong tim thay thanh vien"
            });
        }

        // Kiểm tra đăng ký trùng
        var checkDuplicate = new NpgsqlCommand(
            @"SELECT COUNT(*) FROM registrations
          WHERE member_id = @memberId AND course_id = @courseId", conn);

        checkDuplicate.Parameters.AddWithValue("memberId", request.MemberId);
        checkDuplicate.Parameters.AddWithValue("courseId", courseId);

        var duplicate = (long)await checkDuplicate.ExecuteScalarAsync();

        if (duplicate > 0)
        {
            return Results.Conflict(new
            {
                message = "Thanh vien da dang ky khoa hoc nay"
            });
        }

        // Thêm đăng ký vào database
        var insertSql = @"
        INSERT INTO registrations (member_id, course_id)
        VALUES (@memberId, @courseId)
        RETURNING id;
    ";

        await using var insertCmd = new NpgsqlCommand(insertSql, conn);

        insertCmd.Parameters.AddWithValue("memberId", request.MemberId);
        insertCmd.Parameters.AddWithValue("courseId", courseId);

        var newId = (int)await insertCmd.ExecuteScalarAsync();

        // Trả về kết quả tạo thành công
        return Results.Created(
            $"/api/v1/registrations/{newId}",
            new
            {
                id = newId,
                memberId = request.MemberId,
                courseId = courseId,
                status = "pending"
            });
    });

// Chạy ứng dụng
app.Run();

// Class nhận dữ liệu từ Request JSON
public class CreateRegistrationRequest
{
    public int MemberId { get; set; }
}