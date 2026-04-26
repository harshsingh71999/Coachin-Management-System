using CoachingManagementSystem.Models;
using Microsoft.AspNetCore.Identity;

namespace CoachingManagementSystem.Data
{
    public class DbInitializer
    {
        public static async Task InitializeAsync(ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            // Create database
            await context.Database.EnsureCreatedAsync();

            // Create roles
            var roles = new[] { "Admin", "Staff" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Create default admin user
            const string adminEmail = "admin@coaching.com";
            const string adminPassword = "Admin@123";

            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Admin User",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Create sample batches if none exist
            if (!context.Batches.Any())
            {
                var batches = new[]
                {
                    new Batch
                    {
                        BatchName = "Physics-A",
                        Description = "Advanced Physics for JEE",
                        Subject = "Physics",
                        StartTime = new TimeSpan(10, 0, 0),
                        EndTime = new TimeSpan(12, 0, 0),
                        InstructorName = "Dr. Sharma"
                    },
                    new Batch
                    {
                        BatchName = "Chemistry-B",
                        Description = "Chemistry Fundamentals",
                        Subject = "Chemistry",
                        StartTime = new TimeSpan(2, 0, 0),
                        EndTime = new TimeSpan(4, 0, 0),
                        InstructorName = "Prof. Gupta"
                    },
                    new Batch
                    {
                        BatchName = "Mathematics-A",
                        Description = "Mathematics for Competitive Exams",
                        Subject = "Mathematics",
                        StartTime = new TimeSpan(4, 30, 0),
                        EndTime = new TimeSpan(6, 30, 0),
                        InstructorName = "Dr. Verma"
                    }
                };

                context.Batches.AddRange(batches);
                await context.SaveChangesAsync();
            }

            // Create sample students
            if (!context.Students.Any())
            {
                var students = new[]
                {
                    new Student
                    {
                        Name = "Aman Kumar",
                        Email = "aman@student.com",
                        Phone = "9876543210",
                        Address = "Delhi",
                        BatchId = context.Batches.First().BatchId
                    },
                    new Student
                    {
                        Name = "Priya Sharma",
                        Email = "priya@student.com",
                        Phone = "9876543211",
                        Address = "Bangalore",
                        BatchId = context.Batches.Skip(1).First().BatchId
                    },
                    new Student
                    {
                        Name = "Raj Singh",
                        Email = "raj@student.com",
                        Phone = "9876543212",
                        Address = "Mumbai",
                        BatchId = context.Batches.Skip(2).First().BatchId
                    }
                };

                context.Students.AddRange(students);
                await context.SaveChangesAsync();
            }
        }
    }
}