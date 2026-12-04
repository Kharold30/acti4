using System.Windows.Forms;

namespace CrudLoginWinForms;

public partial class CreateAccountForm : Form
{
    private readonly UserRepository _users = new UserRepository();

    public CreateAccountForm()
    {
        InitializeComponent();
    }

    public string CreatedUsername { get; private set; }

    private void CreateButton_Click(object sender, EventArgs e)
    {
        messageLabel.Text = "";
        string username = usernameTextBox.Text.Trim();
        string password = passwordTextBox.Text;
        string confirm = confirmTextBox.Text;

        if (username.Length < 3 || username.Length > 50)
        {
            messageLabel.Text = "Username must be 3 to 50 characters.";
            return;
        }

        if (password.Length < 6)
        {
            messageLabel.Text = "Password must be at least 6 characters.";
            return;
        }

        if (password != confirm)
        {
            messageLabel.Text = "Passwords do not match.";
            confirmTextBox.Clear();
            confirmTextBox.Focus();
            return;
        }

        try
        {
            if (_users.UsernameExists(username))
            {
                messageLabel.Text = "That username is already taken.";
                usernameTextBox.Focus();
                return;
            }

            _users.CreateUser(username, password);
            CreatedUsername = username;
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Database error:\n" + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}