using CourseHub.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseHub.Controllers;

public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        ViewBag.TotalCourses = _context.Courses.Count();
        ViewBag.TotalAssignments = _context.Assignments.Count();
        ViewBag.CompletedAssignments = _context.Assignments.Count(a => a.IsCompleted);
        ViewBag.PendingAssignments = _context.Assignments.Count(a => !a.IsCompleted);

        var upcomingAssignments = _context.Assignments
            .Include(a => a.Course)
            .Where(a => !a.IsCompleted)
            .OrderBy(a => a.DueDate)
            .Take(5)
            .ToList();

        return View(upcomingAssignments);
    }
}