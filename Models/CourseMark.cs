using System.ComponentModel.DataAnnotations;

namespace StudentTrackWeb.Models;

public class CourseMark
{
    public int CourseId { get; set; }
    public string CourseName { get; set; } = "";

    [Required(ErrorMessage = "Mark is required.")]
    [Range(0, 100, ErrorMessage = "Mark must be between 0 and 100.")]
    public double? Mark { get; set; }
}