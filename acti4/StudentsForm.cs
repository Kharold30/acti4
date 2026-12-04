using System.Windows.Forms;

namespace CrudLoginWinForms;

public partial class StudentsForm : Form
{
    private readonly StudentRepository _repo = new StudentRepository();

    public StudentsForm()
    {
        InitializeComponent();
    }

    private void StudentsForm_Load(object sender, EventArgs e)
    {
        LoadStudents();
    }

    private void AddButton_Click(object sender, EventArgs e)
    {
        using var form = new StudentEditForm(null);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            LoadStudents();
        }
    }

    private void EditButton_Click(object sender, EventArgs e)
    {
        var selected = SelectedStudent();
        if (selected == null)
        {
            MessageBox.Show("Select a student first.", "Edit",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var form = new StudentEditForm(selected);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            LoadStudents();
        }
    }

    private void DeleteButton_Click(object sender, EventArgs e)
    {
        var selected = SelectedStudent();
        if (selected == null)
        {
            MessageBox.Show("Select a student first.", "Delete",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var answer = MessageBox.Show($"Delete {selected.FullName}?", "Confirm delete",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes)
            return;

        try
        {
            _repo.Delete(selected.Id);
            LoadStudents();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Database error:\n" + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RefreshButton_Click(object sender, EventArgs e)
    {
        LoadStudents();
    }

    private void LoadStudents()
    {
        try
        {
            studentsGrid.DataSource = _repo.GetAll();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Database error:\n" + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private Student SelectedStudent()
    {
        return studentsGrid.CurrentRow?.DataBoundItem as Student;
    }
}