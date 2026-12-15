using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using studenttrackingg.Models;
using StudentTrackWeb.Data;
using StudentTrackWeb.Models;
using System.Diagnostics;

namespace StudentTrackWeb.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly Db _db;
    public HomeController(Db db) => _db = db;

    public IActionResult Index()
    {
        var vm = new DashboardViewModel();
        try
        {
            using var conn = _db.Open();
            vm.Students = Count(conn, "Students");
            vm.Departments = Count(conn, "Departments");
            vm.Courses = Count(conn, "Courses");
            vm.Connected = true;
        }
        catch (Exception ex)
        {
            vm.Error = ex.Message;
        }
        return View(vm);
    }

    public IActionResult Privacy() => View();

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
        => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });

    // Table names are fixed constants here, never user input
    private static int Count(MySqlConnection conn, string table)
    {
        using var cmd = new MySqlCommand($"SELECT COUNT(*) FROM {table}", conn);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }
}