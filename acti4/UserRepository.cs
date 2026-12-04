using Microsoft.Data.Sqlite;

namespace CrudLoginWinForms;

public class UserRepository
{
    public bool CheckLogin(string username, string password)
    {
        using var conn = Database.CreateConnection();
        conn.Open();

        using var cmd = new SqliteCommand(
            "SELECT password_hash FROM users WHERE username = @username LIMIT 1", conn);
        cmd.Parameters.AddWithValue("@username", username);

        object result = cmd.ExecuteScalar();
        if (result == null)
            return false;

        return BCrypt.Net.BCrypt.Verify(password, result.ToString());
    }

    public bool UsernameExists(string username)
    {
        using var conn = Database.CreateConnection();
        conn.Open();

        using var cmd = new SqliteCommand(
            "SELECT COUNT(*) FROM users WHERE username = @username", conn);
        cmd.Parameters.AddWithValue("@username", username);

        return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
    }

    public void CreateUser(string username, string password)
    {
        using var conn = Database.CreateConnection();
        conn.Open();

        using var cmd = new SqliteCommand(
            "INSERT INTO users (username, password_hash) VALUES (@username, @hash)", conn);
        cmd.Parameters.AddWithValue("@username", username);
        cmd.Parameters.AddWithValue("@hash", BCrypt.Net.BCrypt.HashPassword(password));
        cmd.ExecuteNonQuery();
    }

    public void EnsureDefaultAdmin(string username, string password)
    {
        if (!UsernameExists(username))
        {
            CreateUser(username, password);
        }
    }
}