using CoachingManagementSystem.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace CoachingManagementSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Batch> Batches { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Fee> Fees { get; set; }
        public DbSet<Performance> Performances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Student-Batch Relationship (One-to-Many)
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Batch)
                .WithMany(b => b.Students)
                .HasForeignKey(s => s.BatchId)
                .OnDelete(DeleteBehavior.SetNull);

            // Student-Attendance Relationship
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Student)
                .WithMany(s => s.Attendances)
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Batch)
                .WithMany(b => b.Attendances)
                .HasForeignKey(a => a.BatchId)
                .OnDelete(DeleteBehavior.Cascade);

            // Student-Fee Relationship
            modelBuilder.Entity<Fee>()
                .HasOne(f => f.Student)
                .WithMany(s => s.Fees)
                .HasForeignKey(f => f.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Student-Performance Relationship
            modelBuilder.Entity<Performance>()
                .HasOne(p => p.Student)
                .WithMany(s => s.Performances)
                .HasForeignKey(p => p.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Decimal precision
            modelBuilder.Entity<Fee>()
                .Property(f => f.Amount)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Performance>()
                .Property(p => p.Marks)
                .HasPrecision(5, 2);

            modelBuilder.Entity<Performance>()
                .Property(p => p.TotalMarks)
                .HasPrecision(5, 2);

            modelBuilder.Entity<Performance>()
                .Property(p => p.Percentage)
                .HasPrecision(5, 2);
        }
    }
}