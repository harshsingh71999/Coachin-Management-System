using CoachingManagementSystem.Data;
using CoachingManagementSystem.Models;
using CoachingManagementSystem.Models.ViewModels;
using CoachingManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CoachingManagementSystem.Controllers
{
    [Authorize]
    public class FeesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;

        public FeesController(ApplicationDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public async Task<IActionResult> Index()
        {
            var fees = await _context.Fees
                .Include(f => f.Student)
                .OrderBy(f => f.IsPaid)
                .ThenByDescending(f => f.DueDate)
                .ToListAsync();

            var viewModels = fees.Select(f => new FeeViewModel
            {
                FeeId = f.FeeId,
                StudentId = f.StudentId,
                StudentName = f.Student.Name,
                Amount = f.Amount,
                DueDate = f.DueDate,
                IsPaid = f.IsPaid,
                PaidDate = f.PaidDate,
                Description = f.Description
            }).ToList();

            return View(viewModels);
        }

        public async Task<IActionResult> PendingFees()
        {
            var fees = await _context.Fees
                .Where(f => !f.IsPaid)
                .Include(f => f.Student)
                .OrderByDescending(f => f.DueDate)
                .ToListAsync();

            var viewModels = fees.Select(f => new FeeViewModel
            {
                FeeId = f.FeeId,
                StudentId = f.StudentId,
                StudentName = f.Student.Name,
                Amount = f.Amount,
                DueDate = f.DueDate,
                IsPaid = f.IsPaid,
                Description = f.Description
            }).ToList();

            return View(viewModels);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult AddFee()
        {
            ViewBag.Students = new SelectList(_context.Students, "StudentId", "Name");
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddFee(FeeViewModel model)
        {
            if (ModelState.IsValid)
            {
                var fee = new Fee
                {
                    StudentId = model.StudentId,
                    Amount = model.Amount,
                    DueDate = model.DueDate,
                    Description = model.Description,
                    IsPaid = false
                };

                _context.Fees.Add(fee);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Fee added successfully!";
                return RedirectToAction("Index");
            }

            ViewBag.Students = new SelectList(_context.Students, "StudentId", "Name", model.StudentId);
            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> MarkAsPaid(int id)
        {
            var fee = await _context.Fees.Include(f => f.Student).FirstOrDefaultAsync(f => f.FeeId == id);
            if (fee != null)
            {
                fee.IsPaid = true;
                fee.PaidDate = DateTime.Now;
                _context.Update(fee);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Fee marked as paid!";
            }

            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var fee = await _context.Fees.FindAsync(id);
            if (fee != null)
            {
                _context.Fees.Remove(fee);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Fee record deleted!";
            }

            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SendReminder()
        {
            var pendingFees = await _context.Fees
                .Where(f => !f.IsPaid)
                .Include(f => f.Student)
                .ToListAsync();

            var groupedByStudent = pendingFees.GroupBy(f => f.Student);

            foreach (var group in groupedByStudent)
            {
                var student = group.Key;
                var fees = group.ToList();

                var feesList = fees.Select(f =>
                    $"Amount: Rs. {f.Amount}, Due Date: {f.DueDate:dd/MM/yyyy}").ToList();

                try
                {
                    await _emailService.SendPendingFeesReminderAsync(
                        student.Email,
                        student.Name,
                        feesList);
                }
                catch (Exception ex)
                {
                    // Log error but continue
                    Console.WriteLine($"Error sending email to {student.Email}: {ex.Message}");
                }
            }

            TempData["SuccessMessage"] = "Reminders sent to all students with pending fees!";
            return RedirectToAction("PendingFees");
        }
    }
}