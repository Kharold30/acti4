using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace CrudLoginWinForms;

partial class StudentsForm
{
    private IContainer components = null;
    private DataGridView studentsGrid;
    private Button addButton;
    private Button editButton;
    private Button deleteButton;
    private Button refreshButton;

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
        studentsGrid = new DataGridView();
        addButton = new Button();
        editButton = new Button();
        deleteButton = new Button();
        refreshButton = new Button();
        ((ISupportInitialize)studentsGrid).BeginInit();
        SuspendLayout();

        studentsGrid.AllowUserToAddRows = false;
        studentsGrid.AllowUserToDeleteRows = false;
        studentsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        studentsGrid.BackgroundColor = Color.White;
        studentsGrid.Location = new Point(12, 12);
        studentsGrid.MultiSelect = false;
        studentsGrid.Name = "studentsGrid";
        studentsGrid.ReadOnly = true;
        studentsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        studentsGrid.Size = new Size(760, 360);

        addButton.Location = new Point(12, 385);
        addButton.Name = "addButton";
        addButton.Size = new Size(90, 30);
        addButton.Text = "Add";
        addButton.UseVisualStyleBackColor = true;
        addButton.Click += AddButton_Click;

        editButton.Location = new Point(112, 385);
        editButton.Name = "editButton";
        editButton.Size = new Size(90, 30);
        editButton.Text = "Edit";
        editButton.UseVisualStyleBackColor = true;
        editButton.Click += EditButton_Click;

        deleteButton.Location = new Point(212, 385);
        deleteButton.Name = "deleteButton";
        deleteButton.Size = new Size(90, 30);
        deleteButton.Text = "Delete";
        deleteButton.UseVisualStyleBackColor = true;
        deleteButton.Click += DeleteButton_Click;

        refreshButton.Location = new Point(312, 385);
        refreshButton.Name = "refreshButton";
        refreshButton.Size = new Size(90, 30);
        refreshButton.Text = "Refresh";
        refreshButton.UseVisualStyleBackColor = true;
        refreshButton.Click += RefreshButton_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(784, 440);
        Controls.Add(refreshButton);
        Controls.Add(deleteButton);
        Controls.Add(editButton);
        Controls.Add(addButton);
        Controls.Add(studentsGrid);
        Load += StudentsForm_Load;
        Name = "StudentsForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Students";
        ((ISupportInitialize)studentsGrid).EndInit();
        ResumeLayout(false);
    }
}