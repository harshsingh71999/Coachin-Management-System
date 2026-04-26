using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoachingManagementSystem.Models
{
    public class Performance
    {
        [Key]
        public int PerformanceId { get; set; }

        [ForeignKey("Student")]
        public int StudentId { get; set; }

        [Required]
        [StringLength(100)]
        public string TestName { get; set; }

        [Required]
        [Range(0, 100, ErrorMessage = "Marks must be between 0 and 100")]
        public decimal Marks { get; set; }

        [Required]
        [Range(0, 100, ErrorMessage = "Total marks must be between 0 and 100")]
        public decimal TotalMarks { get; set; }

        public DateTime TestDate { get; set; } = DateTime.Now;

        public decimal Percentage { get; set; }

        // Add '?' to make these nullable so validation ignores them during POST
        public string? Grade { get; set; }

        public virtual Student? Student { get; set; }

        public void CalculateGrade()
        {
            Percentage = (Marks / TotalMarks) * 100;

            if (Percentage >= 90)
                Grade = "A+";
            else if (Percentage >= 80)
                Grade = "A";
            else if (Percentage >= 70)
                Grade = "B";
            else if (Percentage >= 60)
                Grade = "C";
            else
                Grade = "F";
        }
    }
}