using Microsoft.EntityFrameworkCore;
using ContosoUniversity.Models;
using System.Collections.Generic;

namespace ContosoUniversity.DAL
{
    public class SchoolContext : DbContext
    {

        public SchoolContext(DbContextOptions<SchoolContext> options) : base(options)
        {
            // TODO: EF6 had lazy loading enabled by default
            // To enable in EF Core, add to Program.cs:
            // services.AddDbContext<SchoolContext>(options =>
            //     options.UseLazyLoadingProxies()
            //            .UseSqlServer(connectionString));
            // Requires: Microsoft.EntityFrameworkCore.Proxies package
            // Note: Navigation properties must be virtual
        }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<OfficeAssignment> OfficeAssignments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // TODO: EF6 Conventions.Remove<PluralizingTableNameConvention>() removed - EF Core uses different model configuration
            ;
            modelBuilder.Entity<Course>()
                .HasMany(c => c.Instructors).WithMany(i => i.Courses)
        .UsingEntity<Dictionary<string, object>>(
            "CourseInstructor",
            j => j.HasOne<Instructor>().WithMany().HasForeignKey("InstructorId"),
            j => j.HasOne<Course>().WithMany().HasForeignKey("CourseId"));
        }
    }
}