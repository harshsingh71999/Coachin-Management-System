using CoachingManagementSystem.Data;
using CoachingManagementSystem.Models.ViewModels;
using CoachingManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoachingManagementSystem.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IReportService _reportService;

        public DashboardController(ApplicationDbContext context, IReportService reportService)
        {
            _context = context;
            _reportService = reportService;
        }

        public async Task<IActionResult> Index()
        {
            // ... your existing code to get totals ...

            var topStudents = await _context.Students
                .Select(s => new TopStudentViewModel
                {
                    StudentId = s.StudentId,
                    Name = s.Name,
                    AverageMarks = s.Performances.Any() ? s.Performances.Average(p => p.Marks) : 0,
                    // Simple logic for Grade based on average
                    Grade = s.Performances.Any() ? (s.Performances.Average(p => (p.Marks / p.TotalMarks) * 100) >= 90 ? "A+" :
                                                   s.Performances.Average(p => (p.Marks / p.TotalMarks) * 100) >= 80 ? "A" : "B") : "N/A"
                })
                .OrderByDescending(x => x.AverageMarks)
                .Take(5)
                .ToListAsync();

            var model = new DashboardViewModel
            {
                TotalStudents = await _context.Students.CountAsync(),
                TotalBatches = await _context.Batches.CountAsync(),
                TotalFeesPaid = await _context.Fees.Where(f => f.IsPaid).SumAsync(f => f.Amount),
                TotalFeesPending = await _context.Fees.Where(f => !f.IsPaid).SumAsync(f => f.Amount),
                TopStudents = topStudents // Pass the list here
            };

            return View(model);
        }
    }
}