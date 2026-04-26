using System.ComponentModel.DataAnnotations;

namespace CoachingManagementSystem.Models.ViewModels
{
    public class FeeViewModel
    {
        public int FeeId { get; set; }

        [Required]
        public int StudentId { get; set; }

        public string? StudentName { get; set; }
        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Amount must be positive")]
        public decimal Amount { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        public bool IsPaid { get; set; }

        public DateTime? PaidDate { get; set; }

        public string Description { get; set; }
    }
}