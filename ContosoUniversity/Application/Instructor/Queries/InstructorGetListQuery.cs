namespace ContosoUniversity.Application.Instructor.Queries;

using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;
using ContosoUniversity.Application.Common;
using ContosoUniversity.Application.Common.Interfaces;
using ContosoUniversity.Application.Common.Extensions;
using ContosoUniversity.Models;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc.Rendering;

/// <summary>
/// Query for Index operation.
/// Generated with 70% confidence from InstructorController.Index.
/// </summary>
public record InstructorGetListQuery(
    int? Id,
    int? CourseID
) : IRequest<Result>;

/// <summary>
/// Response DTO for InstructorGetListQuery containing ViewBag/ViewData properties.
/// </summary>
public record InstructorGetListResponseDto
{
    /// <summary>
    /// Gets or initializes Instructors.
    /// </summary>
    public IEnumerable<object> Instructors { get; set; }

    /// <summary>
    /// Gets or initializes InstructorID.
    /// TODO: Review type inference - assigned value: id.Value
    /// </summary>
    public object? InstructorID { get; set; }

    /// <summary>
    /// Gets or initializes Courses.
    /// </summary>
    public IEnumerable<object> Courses { get; set; }

    /// <summary>
    /// Gets or initializes CourseID.
    /// TODO: Review type inference - assigned value: courseID.Value
    /// </summary>
    public object? CourseID { get; set; }

    /// <summary>
    /// Gets or initializes Enrollments.
    /// TODO: Review type inference - assigned value: selectedCourse.Enrollments
    /// </summary>
    public object? Enrollments { get; set; }

}

/// <summary>
/// Handles the InstructorGetListQuery query.
/// TODO: Review implementation - generated with 70% confidence.
/// </summary>
public sealed class InstructorGetListHandler : IRequestHandler<InstructorGetListQuery, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<InstructorGetListHandler> _logger;

    public InstructorGetListHandler(IApplicationDbContext context, ILogger<InstructorGetListHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result> Handle(InstructorGetListQuery request, CancellationToken cancellationToken)
    {
        // Business logic from InstructorController.Index
        var result = new InstructorGetListResponseDto();

        // TODO: Consider converting explicit loads to Include/ThenInclude for better performance:
        // - selectedCourse.Enrollments (Collection)
        // - enrollment.Student (Reference)
        var viewModel = new InstructorIndexData();
        result.Instructors = _context.Instructors.Include(i => i.OfficeAssignment).Include(i => i.Courses.Select(c => c.Department)).OrderBy(i => i.LastName);
        if (request.Id != null)
        {
            result.InstructorID = request.Id.Value;
            result.Courses = await result.Instructors.Where(i => i.ID == request.Id.Value).SingleAsync(cancellationToken).Courses;
        }
        if (request.CourseID != null)
        {
            result.CourseID = request.CourseID.Value;
            var selectedCourse = await result.Courses.Where(x => x.CourseID == request.CourseID).SingleAsync(cancellationToken);
            _context.Entry(selectedCourse).Collection(x => x.Enrollments).Load();
            foreach (var enrollment in selectedCourse.Enrollments)
            {
                _context.Entry(enrollment).Reference(x => x.Student).Load();
            }
            _context.Entry(enrollment).Reference(x => x.Student).Load();
            result.Enrollments = selectedCourse.Enrollments;
        }
        return Result.Success(viewModel);
    }
}
