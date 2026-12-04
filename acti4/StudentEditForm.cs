using System.Windows.Forms;

namespace CrudLoginWinForms;

public partial class StudentEditForm : Form
{
    private readonly StudentRepository _repo = new StudentRepository();
    private readonly Student _existing;

    public StudentEditForm(Student existing)
    {
        _existing = existing;
        InitializeComponent();

        if (existing == null)
        {
            Text = "Add Student";
        }
        else
        {
            Text = "Edit Student";
            fullNameTextBox.Text = existing.FullName;
            emailTextBox.Text = existing.Email;
            courseTextBox.Text = existing.Course;
        }
    }

    private void SaveButton_Click(object sender, EventArgs e)
    {
        string fullName = fullNameTextBox.Text.Trim();
        string email = emailTextBox.Text.Trim();
        string course = courseTextBox.Text.Trim();

        if (fullName == "" || course == "")
        {
            MessageBox.Show("Full name and course are required.", "Missing data",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!email.Contains('@'))
        {
            MessageBox.Show("Please enter a valid email address.", "Invalid email",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var student = new Student { FullName = fullName, Email = email, Course = course };

        try
        {
            if (_existing == null)
            {
                _repo.Create(student);
            }
            else
            {
                student.Id = _existing.Id;
                _repo.Update(student);
            }

            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Database error:\n" + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}