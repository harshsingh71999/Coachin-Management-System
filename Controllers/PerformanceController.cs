using CoachingManagementSystem.Data;
using CoachingManagementSystem.Models;
using CoachingManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CoachingManagementSystem.Controllers
{
    [Authorize]
    public class PerformanceController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IReportService _reportService;

        public PerformanceController(ApplicationDbContext context, IReportService reportService)
        {
            _context = context;
            _reportService = reportService;
        }

        public async Task<IActionResult> Index()
        {
            var performances = await _context.Performances
                .Include(p => p.Student)
                .OrderByDescending(p => p.TestDate)
                .ToListAsync();

            return View(performances);
        }

        public async Task<IActionResult> Report(int studentId)
        {
            var student = await _context.Students.FindAsync(studentId);
            if (student == null)
                return NotFound();

            var performances = await _context.Performances
                .Where(p => p.StudentId == studentId)
                .OrderByDescending(p => p.TestDate)
                .ToListAsync();

            var averageMarks = await _reportService.GetStudentAverageMarksAsync(studentId);

            ViewBag.StudentName = student.Name;
            ViewBag.StudentId = studentId;
            ViewBag.AverageMarks = averageMarks;
            ViewBag.TotalTests = performances.Count();

            return View(performances);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult AddMarks()
        {
            ViewBag.Students = new SelectList(_context.Students, "StudentId", "Name");
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddMarks(Performance model)
        {
            if (ModelState.IsValid)
            {
                model.CalculateGrade();
                _context.Performances.Add(model);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Marks added successfully!";
                return RedirectToAction("Index");
            }

            ViewBag.Students = new SelectList(_context.Students, "StudentId", "Name", model.StudentId);
            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var performance = await _context.Performances.FindAsync(id);
            if (performance != null)
            {
                _context.Performances.Remove(performance);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Performance record deleted!";
            }

            return RedirectToAction("Index");
        }
    }
}