using Microsoft.Data.Sqlite;

namespace CrudLoginWinForms;

public class StudentRepository
{
    public List<Student> GetAll()
    {
        var students = new List<Student>();

        using var conn = Database.CreateConnection();
        conn.Open();

        using var cmd = new SqliteCommand(
            "SELECT id, full_name, email, course FROM students ORDER BY id", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            students.Add(Map(reader));
        }

        return students;
    }

    public void Create(Student student)
    {
        using var conn = Database.CreateConnection();
        conn.Open();

        using var cmd = new SqliteCommand(
            "INSERT INTO students (full_name, email, course) VALUES (@name, @email, @course)", conn);
        AddParameters(cmd, student);
        cmd.ExecuteNonQuery();
    }

    public void Update(Student student)
    {
        using var conn = Database.CreateConnection();
        conn.Open();

        using var cmd = new SqliteCommand(
            "UPDATE students SET full_name = @name, email = @email, course = @course WHERE id = @id", conn);
        AddParameters(cmd, student);
        cmd.Parameters.AddWithValue("@id", student.Id);
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var conn = Database.CreateConnection();
        conn.Open();

        using var cmd = new SqliteCommand("DELETE FROM students WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    private static Student Map(SqliteDataReader reader)
    {
        return new Student
        {
            Id = reader.GetInt32(0),
            FullName = reader.GetString(1),
            Email = reader.GetString(2),
            Course = reader.GetString(3)
        };
    }

    private static void AddParameters(SqliteCommand cmd, Student student)
    {
        cmd.Parameters.AddWithValue("@name", student.FullName);
        cmd.Parameters.AddWithValue("@email", student.Email);
        cmd.Parameters.AddWithValue("@course", student.Course);
    }
}