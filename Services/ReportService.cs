using CoachingManagementSystem.Data;
using CoachingManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CoachingManagementSystem.Services
{
    public interface IReportService
    {
        Task<decimal> GetStudentAverageMarksAsync(int studentId);
        Task<int> GetStudentAttendancePercentageAsync(int studentId);
        Task<List<Fee>> GetPendingFeesAsync();
    }

    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _context;

        public ReportService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<decimal> GetStudentAverageMarksAsync(int studentId)
        {
            var performances = await _context.Performances
                .Where(p => p.StudentId == studentId)
                .ToListAsync();

            if (!performances.Any())
                return 0;

            return performances.Average(p => p.Percentage);
        }

        public async Task<int> GetStudentAttendancePercentageAsync(int studentId)
        {
            var totalAttendance = await _context.Attendances
                .Where(a => a.StudentId == studentId)
                .CountAsync();

            if (totalAttendance == 0)
                return 0;

            var presentCount = await _context.Attendances
                .Where(a => a.StudentId == studentId && a.IsPresent)
                .CountAsync();

            return (presentCount * 100) / totalAttendance;
        }

        public async Task<List<Fee>> GetPendingFeesAsync()
        {
            return await _context.Fees
                .Where(f => !f.IsPaid)
                .Include(f => f.Student)
                .OrderByDescending(f => f.DueDate)
                .ToListAsync();
        }
    }
}