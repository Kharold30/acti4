using Microsoft.Data.Sqlite;

namespace CrudLoginWinForms;

public static class Database
{
    private static readonly string FolderPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "CrudLoginWinForms");

    private static readonly string DbPath = Path.Combine(FolderPath, "crud_login.db");

    private static readonly string ConnectionString = $"Data Source={DbPath}";

    public static SqliteConnection CreateConnection()
    {
        return new SqliteConnection(ConnectionString);
    }

    public static void Initialize()
    {
        Directory.CreateDirectory(FolderPath);

        using var conn = CreateConnection();
        conn.Open();

        Execute(conn, @"
            CREATE TABLE IF NOT EXISTS users (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                username TEXT NOT NULL UNIQUE COLLATE NOCASE,
                password_hash TEXT NOT NULL,
                created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
            )");

        Execute(conn, @"
            CREATE TABLE IF NOT EXISTS students (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                full_name TEXT NOT NULL,
                email TEXT NOT NULL,
                course TEXT NOT NULL,
                created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
            )");

        using var countCmd = new SqliteCommand("SELECT COUNT(*) FROM students", conn);
        if (Convert.ToInt64(countCmd.ExecuteScalar()) == 0)
        {
            Execute(conn, @"
                INSERT INTO students (full_name, email, course) VALUES
                ('person1', 'person1@example.com', 'BSIS'),
                ('person2', 'person2@example.com', 'BSIT')");
        }
    }

    private static void Execute(SqliteConnection conn, string sql)
    {
        using var cmd = new SqliteCommand(sql, conn);
        cmd.ExecuteNonQuery();
    }
}