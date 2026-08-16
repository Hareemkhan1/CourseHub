using CourseHub.Data;
using CourseHub.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CourseHub.Controllers;

public class AssignmentsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AssignmentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Assignments
    public async Task<IActionResult> Index(string? searchString)
    {
        var assignments = _context.Assignments
            .Include(a => a.Course)
            .AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            assignments = assignments.Where(a =>
                a.Title.Contains(searchString) ||
                a.Course!.CourseName.Contains(searchString));
        }

        return View(await assignments.ToListAsync());
    }

    // GET: Assignments/Create
    public IActionResult Create()
    {
        ViewBag.CourseId = new SelectList(_context.Courses, "Id", "CourseName");
        return View();
    }

    // POST: Assignments/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Assignment assignment)
    {
        if (ModelState.IsValid)
        {
            _context.Add(assignment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.CourseId = new SelectList(_context.Courses, "Id", "CourseName", assignment.CourseId);
        return View(assignment);
    }

    // MARK COMPLETE / PENDING
    public async Task<IActionResult> ToggleComplete(int id)
    {
        var assignment = await _context.Assignments.FindAsync(id);

        if (assignment == null)
            return NotFound();

        assignment.IsCompleted = !assignment.IsCompleted;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}