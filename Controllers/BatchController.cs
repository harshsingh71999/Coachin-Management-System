using CoachingManagementSystem.Data;
using CoachingManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoachingManagementSystem.Controllers
{
    [Authorize]
    public class BatchController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BatchController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var batches = await _context.Batches
                .Include(b => b.Students)
                .ToListAsync();
            return View(batches);
        }

        public async Task<IActionResult> Details(int id)
        {
            var batch = await _context.Batches
                .Include(b => b.Students)
                .Include(b => b.Attendances)
                .FirstOrDefaultAsync(b => b.BatchId == id);

            if (batch == null)
                return NotFound();

            return View(batch);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Batch model)
        {
            if (ModelState.IsValid)
            {
                _context.Batches.Add(model);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Batch created successfully!";
                return RedirectToAction("Index");
            }

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var batch = await _context.Batches.FindAsync(id);
            if (batch == null)
                return NotFound();

            return View(batch);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Batch model)
        {
            if (id != model.BatchId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(model);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Batch updated successfully!";
                    return RedirectToAction("Index");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BatchExists(model.BatchId))
                        return NotFound();
                    throw;
                }
            }

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var batch = await _context.Batches.FindAsync(id);
            if (batch != null)
            {
                _context.Batches.Remove(batch);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Batch deleted successfully!";
            }

            return RedirectToAction("Index");
        }

        private bool BatchExists(int id)
        {
            return _context.Batches.Any(e => e.BatchId == id);
        }
    }
}