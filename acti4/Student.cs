using System.ComponentModel;

namespace CrudLoginWinForms;

public class Student
{
    public int Id { get; set; }

    [DisplayName("Full Name")]
    public string FullName { get; set; }

    public string Email { get; set; }

    public string Course { get; set; }
}