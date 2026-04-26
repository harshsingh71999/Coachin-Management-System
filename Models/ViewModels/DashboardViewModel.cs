// CoachingManagementSystem/Models/ViewModels/DashboardViewModel.cs
namespace CoachingManagementSystem.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalStudents { get; set; }
        public int TotalBatches { get; set; }
        public decimal TotalFeesPaid { get; set; }
        public decimal TotalFeesPending { get; set; }

        // Add this property
        public List<TopStudentViewModel> TopStudents { get; set; } = new List<TopStudentViewModel>();
    }

    public class TopStudentViewModel
    {
        public int StudentId { get; set; }
        public string Name { get; set; }
        public decimal AverageMarks { get; set; }
        public string Grade { get; set; }
    }
}