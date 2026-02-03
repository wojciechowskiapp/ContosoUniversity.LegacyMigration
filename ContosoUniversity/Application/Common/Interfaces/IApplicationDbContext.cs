namespace ContosoUniversity.Application.Common.Interfaces;

using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;
using ContosoUniversity.Models;

/// <summary>
/// Defines the application database context contract for dependency injection.
/// Implemented by the infrastructure layer's DbContext.
/// </summary>
public interface IApplicationDbContext
{
    /// <summary>
    /// Gets the DbSet for Course entities.
    /// </summary>
    DbSet<Course> Courses { get; }

    /// <summary>
    /// Gets the DbSet for Department entities.
    /// </summary>
    DbSet<Department> Departments { get; }

    /// <summary>
    /// Gets the DbSet for Enrollment entities.
    /// </summary>
    DbSet<Enrollment> Enrollments { get; }

    /// <summary>
    /// Gets the DbSet for Instructor entities.
    /// </summary>
    DbSet<Instructor> Instructors { get; }

    /// <summary>
    /// Gets the DbSet for OfficeAssignment entities.
    /// </summary>
    DbSet<OfficeAssignment> OfficeAssignments { get; }

    /// <summary>
    /// Gets the DbSet for Student entities.
    /// </summary>
    DbSet<Student> Students { get; }

    /// <summary>
    /// Asynchronously saves all changes made in this context to the database.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The number of state entries written to the database.</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
