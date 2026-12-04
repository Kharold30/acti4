namespace CrudLoginWinForms;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        try
        {
            Database.Initialize();
            new UserRepository().EnsureDefaultAdmin("admin", "admin123");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Could not set up the database.\n\n" + ex.Message +
                "\n\nCheck that MySQL is running and that the password in Database.cs is correct.",
                "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        using var login = new LoginForm();
        if (login.ShowDialog() == DialogResult.OK)
        {
            Application.Run(new StudentsForm());
        }
    }
}