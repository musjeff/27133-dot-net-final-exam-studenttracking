using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySqlConnector;
using StudentTrackWeb.Data;
using StudentTrackWeb.Models;

namespace StudentTrackWeb.Controllers;

[Authorize]
public class StudentsController : Controller
{
    private readonly StudentRepository _repo;
    public StudentsController(StudentRepository repo) => _repo = repo;

    // READ: list + search + summary
    public IActionResult Index(string? search)
    {
        ViewBag.Search = search;
        var students = new List<Student>();
        try { students = _repo.GetAll(search); }
        catch (Exception ex) { ViewBag.Error = "Database error: " + ex.Message; }

        ViewBag.Total = students.Count;
        ViewBag.AvgGpa = students.Count == 0 ? "N/A" : students.Average(x => x.Gpa).ToString("0.00");
        var top = students.OrderByDescending(x => x.Gpa).FirstOrDefault();
        ViewBag.Top = top == null ? "N/A" : $"{top.Name} ({top.Gpa:0.00})";
        return View(students);
    }

    // READ: one student
    public IActionResult Details(int id)
    {
        try
        {
            var s = _repo.GetById(id);
            if (s == null) return NotFound();
            return View(s);
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Database error: " + ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    // CREATE (form)
    [HttpGet]
    public IActionResult Create()
    {
        try
        {
            var s = new Student { Marks = _repo.GetCourseMarks() };
            FillLists(s);
            return View(s);
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Database error: " + ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    // CREATE (save)
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(Student s)
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(s.Email) && _repo.EmailExists(s.Email, 0))
                ModelState.AddModelError(nameof(Student.Email), "A student with this email already exists.");

            if (!ModelState.IsValid) { FillLists(s); return View(s); }

            Clean(s);
            _repo.Insert(s);
            TempData["Success"] = $"Student \"{s.Name}\" was added successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
        {
            ModelState.AddModelError(nameof(Student.Email), "A student with this email already exists.");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Database error: " + ex.Message);
        }
        FillLists(s);
        return View(s);
    }

    // UPDATE (form)
    [HttpGet]
    public IActionResult Edit(int id)
    {
        try
        {
            var s = _repo.GetById(id);
            if (s == null) return NotFound();
            s.SemesterId ??= _repo.GetSemesters().FirstOrDefault()?.Id;
            FillLists(s);
            return View(s);
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Database error: " + ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    // UPDATE (save)
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Student s)
    {
        s.StudentId = id;
        try
        {
            if (!string.IsNullOrWhiteSpace(s.Email) && _repo.EmailExists(s.Email, id))
                ModelState.AddModelError(nameof(Student.Email), "Another student already uses this email.");

            if (!ModelState.IsValid) { FillLists(s); return View(s); }

            Clean(s);
            _repo.Update(s);
            TempData["Success"] = $"Student \"{s.Name}\" was updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
        {
            ModelState.AddModelError(nameof(Student.Email), "Another student already uses this email.");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Database error: " + ex.Message);
        }
        FillLists(s);
        return View(s);
    }

    // DELETE (confirmation page)
    [HttpGet]
    public IActionResult Delete(int id)
    {
        try
        {
            var s = _repo.GetById(id);
            if (s == null) return NotFound();
            return View(s);
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Database error: " + ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    // DELETE (after "Yes")
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        try
        {
            _repo.Delete(id);
            TempData["Success"] = "Student was deleted.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Database error: " + ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    private void FillLists(Student s)
    {
        ViewBag.Departments = new SelectList(_repo.GetDepartments(), "Id", "Name", s.DepartmentId);
        ViewBag.Semesters = new SelectList(_repo.GetSemesters(), "Id", "Name", s.SemesterId);
    }

    private static void Clean(Student s)
    {
        s.Name = s.Name.Trim();
        s.Email = s.Email.Trim();
    }
}