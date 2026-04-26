using Coaching_Management_System.Models;
using System.ComponentModel.DataAnnotations;

namespace CoachingManagementSystem.Models
{
    public class Batch
    {
        [Key]
        public int BatchId { get; set; }

        [Required(ErrorMessage = "Batch name is required")]
        [StringLength(100)]
        public string BatchName { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required(ErrorMessage = "Start time is required")]
        [DataType(DataType.Time)]
        public TimeSpan StartTime { get; set; }

        [Required(ErrorMessage = "End time is required")]
        [DataType(DataType.Time)]
        public TimeSpan EndTime { get; set; }

        [Required(ErrorMessage = "Subject is required")]
        [StringLength(100)]
        public string Subject { get; set; }

        [StringLength(100)]
        public string InstructorName { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        public virtual ICollection<Student> Students { get; set; } = new List<Student>();
        public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    }
}