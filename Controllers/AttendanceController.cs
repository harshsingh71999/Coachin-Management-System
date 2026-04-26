using CoachingManagementSystem.Data;
using CoachingManagementSystem.Models;
using CoachingManagementSystem.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CoachingManagementSystem.Controllers
{
    [Authorize]
    public class AttendanceController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AttendanceController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var attendances = await _context.Attendances
                .Include(a => a.Student)
                .Include(a => a.Batch)
                .OrderByDescending(a => a.AttendanceDate)
                .ToListAsync();

            // Add this line to fetch batches for the dropdown
            ViewBag.Batches = await _context.Batches.ToListAsync();

            var viewModels = attendances.Select(a => new AttendanceViewModel
            {
                AttendanceId = a.AttendanceId,
                StudentId = a.StudentId,
                BatchId = a.BatchId,
                StudentName = a.Student.Name,
                BatchName = a.Batch.BatchName,
                AttendanceDate = a.AttendanceDate,
                IsPresent = a.IsPresent,
                Remarks = a.Remarks
            }).ToList();

            return View(viewModels);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> MarkAttendance(int batchId)
        {
            var batch = await _context.Batches
                .Include(b => b.Students)
                .FirstOrDefaultAsync(b => b.BatchId == batchId);

            if (batch == null)
                return NotFound();

            var model = new MarkAttendanceViewModel
            {
                BatchId = batchId,
                BatchName = batch.BatchName,
                AttendanceDate = DateTime.Now,
                Students = batch.Students.Select(s => new StudentAttendanceViewModel
                {
                    StudentId = s.StudentId,
                    StudentName = s.Name,
                    IsPresent = true
                }).ToList()
            };

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAttendance(MarkAttendanceViewModel model)
        {
            // Check if Students list actually came through
            if (model.Students == null || !model.Students.Any())
            {
                ModelState.AddModelError("", "No student records were received.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    foreach (var s in model.Students)
                    {
                        var attendance = new Attendance
                        {
                            StudentId = s.StudentId,
                            BatchId = model.BatchId,
                            AttendanceDate = model.AttendanceDate,
                            IsPresent = s.IsPresent,
                            Remarks = s.Remarks
                        };
                        _context.Attendances.Add(attendance);
                    }
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Unable to save: " + ex.Message);
                }
            }

            // If we are here, something failed. 
            // Log the errors to see why ModelState is invalid
            var errors = ModelState.Values.SelectMany(v => v.Errors);
            return View(model);
        }
        public async Task<IActionResult> Report(int studentId)
        {
            var student = await _context.Students.FindAsync(studentId);
            if (student == null)
                return NotFound();

            var attendances = await _context.Attendances
                .Where(a => a.StudentId == studentId)
                .Include(a => a.Batch)
                .OrderByDescending(a => a.AttendanceDate)
                .ToListAsync();

            var viewModels = attendances.Select(a => new AttendanceViewModel
            {
                AttendanceId = a.AttendanceId,
                StudentId = a.StudentId,
                BatchId = a.BatchId,
                StudentName = a.Student.Name,
                BatchName = a.Batch.BatchName,
                AttendanceDate = a.AttendanceDate,
                IsPresent = a.IsPresent,
                Remarks = a.Remarks
            }).ToList();

            ViewBag.StudentName = student.Name;
            ViewBag.StudentId = studentId;

            if (attendances.Any())
            {
                var attendancePercentage = (attendances.Count(a => a.IsPresent) * 100) / attendances.Count();
                ViewBag.AttendancePercentage = attendancePercentage;
            }

            return View(viewModels);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var attendance = await _context.Attendances.FindAsync(id);
            if (attendance != null)
            {
                _context.Attendances.Remove(attendance);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Attendance record deleted!";
            }

            return RedirectToAction("Index");
        }
    }
}