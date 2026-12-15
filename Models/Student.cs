using System.ComponentModel.DataAnnotations;

namespace StudentTrackWeb.Models;

public class Student
{
    public int StudentId { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, ErrorMessage = "Name can be at most 100 characters.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Age is required.")]
    [Range(5, 100, ErrorMessage = "Age must be a whole number between 5 and 100.")]
    public int? Age { get; set; }

    [Required(ErrorMessage = "Email is required.")]
    [StringLength(100, ErrorMessage = "Email can be at most 100 characters.")]
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Email must contain '@' and '.'.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Please select a department.")]
    [Display(Name = "Department")]
    public int? DepartmentId { get; set; }

    [Required(ErrorMessage = "Please select a semester.")]
    [Display(Name = "Semester")]
    public int? SemesterId { get; set; }

    // Display only (not posted by the form)
    public string DepartmentName { get; set; } = "";
    public double Gpa { get; set; }   // comes from vw_StudentGPA, never stored

    public List<CourseMark> Marks { get; set; } = new();
}