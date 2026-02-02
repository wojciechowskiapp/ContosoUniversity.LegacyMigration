using Microsoft.EntityFrameworkCore;
using ContosoUniversity.Models;
using System.Collections.Generic;

namespace ContosoUniversity.DAL
{
    public class SchoolContext : DbContext
    {
        public DbSet<Course> Courses { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<OfficeAssignment> OfficeAssignments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            modelBuilder.Entity<Course>()
                .HasMany(c => c.Instructors).WithMany(i => i.Courses)
        .UsingEntity<Dictionary<string, object>>(
            "CourseInstructor",
            j => j.HasOne<Instructor>().WithMany().HasForeignKey("InstructorId"),
            j => j.HasOne<Course>().WithMany().HasForeignKey("CourseId"));
        }
    }
}