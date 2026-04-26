using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoachingManagementSystem.Models
{
    public class Attendance
    {
        [Key]
        public int AttendanceId { get; set; }

        [ForeignKey("Student")]
        public int StudentId { get; set; }

        [ForeignKey("Batch")]
        public int BatchId { get; set; }

        [Required]
        public DateTime AttendanceDate { get; set; }

        [Required]
        public bool IsPresent { get; set; }

        [StringLength(500)]
        public string Remarks { get; set; }

        public virtual Student? Student { get; set; } // Add '?' to make nullable
        public virtual Batch? Batch { get; set; }
    }
}