using MySqlConnector;
using StudentTrackWeb.Models;

namespace StudentTrackWeb.Data;

public class StudentRepository
{
    private readonly Db _db;
    public StudentRepository(Db db) => _db = db;

    private const string StudentSelect = @"
        SELECT s.StudentId, s.Name, s.Age, s.Email, s.DepartmentId, d.DepartmentName, g.GPA
        FROM Students s
        JOIN Departments d ON d.DepartmentId = s.DepartmentId
        LEFT JOIN vw_StudentGPA g ON g.StudentId = s.StudentId";

    private static Student ReadStudent(MySqlDataReader r) => new Student
    {
        StudentId = r.GetInt32(0),
        Name = r.GetString(1),
        Age = r.GetInt32(2),
        Email = r.GetString(3),
        DepartmentId = r.GetInt32(4),
        DepartmentName = r.GetString(5),
        Gpa = r.IsDBNull(6) ? 0 : Convert.ToDouble(r.GetValue(6))
    };

    // READ: list, with optional search by name or ID
    public List<Student> GetAll(string? search)
    {
        var list = new List<Student>();
        using var conn = _db.Open();

        bool hasSearch = !string.IsNullOrWhiteSpace(search);
        string sql = StudentSelect;
        if (hasSearch) sql += " WHERE s.Name LIKE @s OR CAST(s.StudentId AS CHAR) LIKE @s";
        sql += " ORDER BY s.StudentId";

        using var cmd = new MySqlCommand(sql, conn);
        if (hasSearch) cmd.Parameters.AddWithValue("@s", "%" + search!.Trim() + "%");

        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(ReadStudent(r));
        return list;
    }

    // READ: one student with all 9 courses (marks may be empty)
    public Student? GetById(int id)
    {
        using var conn = _db.Open();
        Student? s = null;

        using (var cmd = new MySqlCommand(StudentSelect + " WHERE s.StudentId=@id", conn))
        {
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            if (r.Read()) s = ReadStudent(r);
        }
        if (s == null) return null;

        using (var cmd = new MySqlCommand(@"
            SELECT c.CourseId, c.CourseName, e.Mark, e.SemesterId
            FROM Courses c
            LEFT JOIN Enrollments e ON e.CourseId = c.CourseId AND e.StudentId = @id
            ORDER BY c.CourseId", conn))
        {
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                s.Marks.Add(new CourseMark
                {
                    CourseId = r.GetInt32(0),
                    CourseName = r.GetString(1),
                    Mark = r.IsDBNull(2) ? null : Convert.ToDouble(r.GetValue(2))
                });
                if (!r.IsDBNull(3)) s.SemesterId = r.GetInt32(3);
            }
        }
        return s;
    }

    // The 9 courses with empty marks (for the Create form)
    public List<CourseMark> GetCourseMarks()
    {
        var list = new List<CourseMark>();
        using var conn = _db.Open();
        using var cmd = new MySqlCommand("SELECT CourseId, CourseName FROM Courses ORDER BY CourseId", conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new CourseMark { CourseId = r.GetInt32(0), CourseName = r.GetString(1) });
        return list;
    }

    public List<Lookup> GetDepartments() =>
        GetLookups("SELECT DepartmentId, DepartmentName FROM Departments ORDER BY DepartmentName");

    public List<Lookup> GetSemesters() =>
        GetLookups("SELECT SemesterId, SemesterName FROM Semesters ORDER BY SemesterId");

    private List<Lookup> GetLookups(string sql)
    {
        var list = new List<Lookup>();
        using var conn = _db.Open();
        using var cmd = new MySqlCommand(sql, conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new Lookup { Id = r.GetInt32(0), Name = r.GetString(1) });
        return list;
    }

    // Duplicate check (excludeId = the student being edited, or 0 when adding)
    public bool EmailExists(string email, int excludeId)
    {
        using var conn = _db.Open();
        using var cmd = new MySqlCommand(
            "SELECT COUNT(*) FROM Students WHERE Email=@e AND StudentId<>@id", conn);
        cmd.Parameters.AddWithValue("@e", email.Trim());
        cmd.Parameters.AddWithValue("@id", excludeId);
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    // CREATE: 1 student row + 9 enrollment rows in one transaction
    public int Insert(Student s)
    {
        using var conn = _db.Open();
        using var tx = conn.BeginTransaction();

        using var cmd = new MySqlCommand(
            "INSERT INTO Students(Name,Age,Email,DepartmentId) VALUES(@n,@a,@e,@d)", conn, tx);
        cmd.Parameters.AddWithValue("@n", s.Name);
        cmd.Parameters.AddWithValue("@a", s.Age!.Value);
        cmd.Parameters.AddWithValue("@e", s.Email);
        cmd.Parameters.AddWithValue("@d", s.DepartmentId!.Value);
        cmd.ExecuteNonQuery();
        int id = (int)cmd.LastInsertedId;

        InsertMarks(conn, tx, id, s);
        tx.Commit();
        return id;
    }

    // UPDATE
    public void Update(Student s)
    {
        using var conn = _db.Open();
        using var tx = conn.BeginTransaction();

        using (var cmd = new MySqlCommand(
            "UPDATE Students SET Name=@n, Age=@a, Email=@e, DepartmentId=@d WHERE StudentId=@id",
            conn, tx))
        {
            cmd.Parameters.AddWithValue("@n", s.Name);
            cmd.Parameters.AddWithValue("@a", s.Age!.Value);
            cmd.Parameters.AddWithValue("@e", s.Email);
            cmd.Parameters.AddWithValue("@d", s.DepartmentId!.Value);
            cmd.Parameters.AddWithValue("@id", s.StudentId);
            cmd.ExecuteNonQuery();
        }

        using (var del = new MySqlCommand("DELETE FROM Enrollments WHERE StudentId=@id", conn, tx))
        {
            del.Parameters.AddWithValue("@id", s.StudentId);
            del.ExecuteNonQuery();
        }

        InsertMarks(conn, tx, s.StudentId, s);
        tx.Commit();
    }

    // DELETE (enrollments are removed automatically by ON DELETE CASCADE)
    public void Delete(int id)
    {
        using var conn = _db.Open();
        using var cmd = new MySqlCommand("DELETE FROM Students WHERE StudentId=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    private static void InsertMarks(MySqlConnection conn, MySqlTransaction tx, int studentId, Student s)
    {
        foreach (var m in s.Marks)
        {
            using var cmd = new MySqlCommand(
                "INSERT INTO Enrollments(StudentId,CourseId,SemesterId,Mark) VALUES(@s,@c,@sem,@m)",
                conn, tx);
            cmd.Parameters.AddWithValue("@s", studentId);
            cmd.Parameters.AddWithValue("@c", m.CourseId);
            cmd.Parameters.AddWithValue("@sem", s.SemesterId!.Value);
            cmd.Parameters.AddWithValue("@m", m.Mark!.Value);
            cmd.ExecuteNonQuery();
        }
    }
}