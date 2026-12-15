namespace StudentTrackWeb.Models;

public class DashboardViewModel
{
    public bool Connected { get; set; }
    public string? Error { get; set; }
    public int Students { get; set; }
    public int Departments { get; set; }
    public int Courses { get; set; }
}