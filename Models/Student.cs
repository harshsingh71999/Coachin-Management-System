using Coaching_Management_System.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation; // Add this if you want to use [ValidateNever]

namespace CoachingManagementSystem.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Student name is required")]
        [StringLength(100)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone is required")]
        [StringLength(15)]
        public string Phone { get; set; }

        [StringLength(500)]
        public string? Address { get; set; } // Made nullable

        [Required]
        public DateTime EnrollmentDate { get; set; } = DateTime.Now;

        [ForeignKey("Batch")]
        public int? BatchId { get; set; }

        // FIX 1: Make this nullable with '?' so the form doesn't require the whole object
        public virtual Batch? Batch { get; set; }

        // FIX 2: Make collections nullable or ensure they are initialized (as you did) 
        // but mark them to be ignored by validation
        public virtual ICollection<Attendance>? Attendances { get; set; } = new List<Attendance>();
        public virtual ICollection<Fee>? Fees { get; set; } = new List<Fee>();
        public virtual ICollection<Performance>? Performances { get; set; } = new List<Performance>();
    }
}