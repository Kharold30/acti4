using System.Drawing;
using System.Windows.Forms;

namespace CrudLoginWinForms;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;
    private Label titleLabel;
    private Label usernameLabel;
    private TextBox usernameTextBox;
    private Label passwordLabel;
    private TextBox passwordTextBox;
    private Label messageLabel;
    private Button loginButton;
    private Button createAccountButton;
    private Button cancelButton;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        titleLabel = new Label();
        usernameLabel = new Label();
        usernameTextBox = new TextBox();
        passwordLabel = new Label();
        passwordTextBox = new TextBox();
        messageLabel = new Label();
        loginButton = new Button();
        createAccountButton = new Button();
        cancelButton = new Button();
        SuspendLayout();

        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
        titleLabel.Location = new Point(20, 15);
        titleLabel.Name = "titleLabel";
        titleLabel.Text = "Sign in";

        usernameLabel.AutoSize = true;
        usernameLabel.Location = new Point(20, 60);
        usernameLabel.Name = "usernameLabel";
        usernameLabel.Text = "Username:";

        usernameTextBox.Location = new Point(110, 57);
        usernameTextBox.Name = "usernameTextBox";
        usernameTextBox.Width = 190;

        passwordLabel.AutoSize = true;
        passwordLabel.Location = new Point(20, 97);
        passwordLabel.Name = "passwordLabel";
        passwordLabel.Text = "Password:";

        passwordTextBox.Location = new Point(110, 94);
        passwordTextBox.Name = "passwordTextBox";
        passwordTextBox.UseSystemPasswordChar = true;
        passwordTextBox.Width = 190;

        messageLabel.ForeColor = Color.Firebrick;
        messageLabel.Location = new Point(20, 130);
        messageLabel.Name = "messageLabel";
        messageLabel.Size = new Size(300, 20);

        loginButton.Location = new Point(20, 160);
        loginButton.Name = "loginButton";
        loginButton.Size = new Size(90, 30);
        loginButton.Text = "Log in";
        loginButton.UseVisualStyleBackColor = true;
        loginButton.Click += LoginButton_Click;

        createAccountButton.Location = new Point(120, 160);
        createAccountButton.Name = "createAccountButton";
        createAccountButton.Size = new Size(120, 30);
        createAccountButton.Text = "Create account";
        createAccountButton.UseVisualStyleBackColor = true;
        createAccountButton.Click += CreateAccountButton_Click;

        cancelButton.DialogResult = DialogResult.Cancel;
        cancelButton.Location = new Point(250, 160);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(70, 30);
        cancelButton.Text = "Cancel";
        cancelButton.UseVisualStyleBackColor = true;

        AcceptButton = loginButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = cancelButton;
        ClientSize = new Size(340, 210);
        Controls.Add(cancelButton);
        Controls.Add(createAccountButton);
        Controls.Add(loginButton);
        Controls.Add(messageLabel);
        Controls.Add(passwordTextBox);
        Controls.Add(passwordLabel);
        Controls.Add(usernameTextBox);
        Controls.Add(usernameLabel);
        Controls.Add(titleLabel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Login";
        ResumeLayout(false);
        PerformLayout();
    }
}