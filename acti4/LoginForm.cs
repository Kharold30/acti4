using System.Drawing;
using System.Windows.Forms;

namespace CrudLoginWinForms;

public partial class LoginForm : Form
{
    private readonly UserRepository _users = new UserRepository();

    public LoginForm()
    {
        InitializeComponent();
    }

    private void LoginButton_Click(object sender, EventArgs e)
    {
        ShowMessage("", Color.Firebrick);
        string username = usernameTextBox.Text.Trim();
        string password = passwordTextBox.Text;

        if (username == "" || password == "")
        {
            ShowMessage("Enter your username and password.", Color.Firebrick);
            return;
        }

        try
        {
            if (_users.CheckLogin(username, password))
            {
                DialogResult = DialogResult.OK;
            }
            else
            {
                ShowMessage("Invalid username or password.", Color.Firebrick);
                passwordTextBox.Clear();
                passwordTextBox.Focus();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Database error:\n" + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CreateAccountButton_Click(object sender, EventArgs e)
    {
        using var form = new CreateAccountForm();
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            usernameTextBox.Text = form.CreatedUsername;
            passwordTextBox.Clear();
            passwordTextBox.Focus();
            ShowMessage("Account created. Log in to continue.", Color.DarkGreen);
        }
    }

    private void ShowMessage(string text, Color color)
    {
        messageLabel.ForeColor = color;
        messageLabel.Text = text;
    }
}