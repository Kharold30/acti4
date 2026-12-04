using System.Drawing;
using System.Windows.Forms;

namespace CrudLoginWinForms;

partial class StudentEditForm
{
    private System.ComponentModel.IContainer components = null;
    private Label fullNameLabel;
    private TextBox fullNameTextBox;
    private Label emailLabel;
    private TextBox emailTextBox;
    private Label courseLabel;
    private TextBox courseTextBox;
    private Button saveButton;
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
        fullNameLabel = new Label();
        fullNameTextBox = new TextBox();
        emailLabel = new Label();
        emailTextBox = new TextBox();
        courseLabel = new Label();
        courseTextBox = new TextBox();
        saveButton = new Button();
        cancelButton = new Button();
        SuspendLayout();

        fullNameLabel.AutoSize = true;
        fullNameLabel.Location = new Point(20, 25);
        fullNameLabel.Name = "fullNameLabel";
        fullNameLabel.Text = "Full name:";

        fullNameTextBox.Location = new Point(110, 22);
        fullNameTextBox.Name = "fullNameTextBox";
        fullNameTextBox.Width = 240;

        emailLabel.AutoSize = true;
        emailLabel.Location = new Point(20, 62);
        emailLabel.Name = "emailLabel";
        emailLabel.Text = "Email:";

        emailTextBox.Location = new Point(110, 59);
        emailTextBox.Name = "emailTextBox";
        emailTextBox.Width = 240;

        courseLabel.AutoSize = true;
        courseLabel.Location = new Point(20, 99);
        courseLabel.Name = "courseLabel";
        courseLabel.Text = "Course:";

        courseTextBox.Location = new Point(110, 96);
        courseTextBox.Name = "courseTextBox";
        courseTextBox.Width = 240;

        saveButton.Location = new Point(190, 145);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(80, 30);
        saveButton.Text = "Save";
        saveButton.UseVisualStyleBackColor = true;
        saveButton.Click += SaveButton_Click;

        cancelButton.DialogResult = DialogResult.Cancel;
        cancelButton.Location = new Point(280, 145);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(80, 30);
        cancelButton.Text = "Cancel";
        cancelButton.UseVisualStyleBackColor = true;

        AcceptButton = saveButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = cancelButton;
        ClientSize = new Size(380, 200);
        Controls.Add(cancelButton);
        Controls.Add(saveButton);
        Controls.Add(courseTextBox);
        Controls.Add(courseLabel);
        Controls.Add(emailTextBox);
        Controls.Add(emailLabel);
        Controls.Add(fullNameTextBox);
        Controls.Add(fullNameLabel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "StudentEditForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Edit Student";
        ResumeLayout(false);
        PerformLayout();
    }
}