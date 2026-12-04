using System.Drawing;
using System.Windows.Forms;

namespace CrudLoginWinForms;

partial class CreateAccountForm
{
    private System.ComponentModel.IContainer components = null;
    private Label titleLabel;
    private Label usernameLabel;
    private TextBox usernameTextBox;
    private Label passwordLabel;
    private TextBox passwordTextBox;
    private Label confirmLabel;
    private TextBox confirmTextBox;
    private Label messageLabel;
    private Button createButton;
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
        confirmLabel = new Label();
        confirmTextBox = new TextBox();
        messageLabel = new Label();
        createButton = new Button();
        cancelButton = new Button();
        SuspendLayout();

        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
        titleLabel.Location = new Point(20, 15);
        titleLabel.Name = "titleLabel";
        titleLabel.Text = "Create account";

        usernameLabel.AutoSize = true;
        usernameLabel.Location = new Point(20, 60);
        usernameLabel.Name = "usernameLabel";
        usernameLabel.Text = "Username:";

        usernameTextBox.Location = new Point(130, 57);
        usernameTextBox.Name = "usernameTextBox";
        usernameTextBox.Width = 190;

        passwordLabel.AutoSize = true;
        passwordLabel.Location = new Point(20, 97);
        passwordLabel.Name = "passwordLabel";
        passwordLabel.Text = "Password:";

        passwordTextBox.Location = new Point(130, 94);
        passwordTextBox.Name = "passwordTextBox";
        passwordTextBox.UseSystemPasswordChar = true;
        passwordTextBox.Width = 190;

        confirmLabel.AutoSize = true;
        confirmLabel.Location = new Point(20, 134);
        confirmLabel.Name = "confirmLabel";
        confirmLabel.Text = "Confirm password:";

        confirmTextBox.Location = new Point(130, 131);
        confirmTextBox.Name = "confirmTextBox";
        confirmTextBox.UseSystemPasswordChar = true;
        confirmTextBox.Width = 190;

        messageLabel.ForeColor = Color.Firebrick;
        messageLabel.Location = new Point(20, 167);
        messageLabel.Name = "messageLabel";
        messageLabel.Size = new Size(300, 20);

        createButton.Location = new Point(130, 200);
        createButton.Name = "createButton";
        createButton.Size = new Size(110, 30);
        createButton.Text = "Create account";
        createButton.UseVisualStyleBackColor = true;
        createButton.Click += CreateButton_Click;

        cancelButton.DialogResult = DialogResult.Cancel;
        cancelButton.Location = new Point(250, 200);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(70, 30);
        cancelButton.Text = "Cancel";
        cancelButton.UseVisualStyleBackColor = true;

        AcceptButton = createButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = cancelButton;
        ClientSize = new Size(340, 250);
        Controls.Add(cancelButton);
        Controls.Add(createButton);
        Controls.Add(messageLabel);
        Controls.Add(confirmTextBox);
        Controls.Add(confirmLabel);
        Controls.Add(passwordTextBox);
        Controls.Add(passwordLabel);
        Controls.Add(usernameTextBox);
        Controls.Add(usernameLabel);
        Controls.Add(titleLabel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "CreateAccountForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Create Account";
        ResumeLayout(false);
        PerformLayout();
    }
}