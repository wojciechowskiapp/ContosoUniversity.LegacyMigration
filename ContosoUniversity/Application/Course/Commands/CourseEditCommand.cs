namespace ContosoUniversity.Application.Course.Commands;

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ContosoUniversity.Application.Common;
using ContosoUniversity.Application.Common.Interfaces;
using ContosoUniversity.Models;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Rendering;

/// <summary>
/// Command for Edit operation.
/// Generated with 75% confidence from CourseController.Edit.
/// </summary>
public record CourseEditCommand(Course Course) : IRequest<Result>;

/// <summary>
/// Response DTO for CourseEditCommand containing ViewBag/ViewData properties.
/// </summary>
public record CourseEditResponseDto
{
    /// <summary>
    /// Gets or initializes DepartmentID.
    /// </summary>
    public IEnumerable<SelectListItem> DepartmentID { get; set; }

}

/// <summary>
/// Handles the CourseEditCommand command.
/// TODO: Review implementation - generated with 75% confidence.
/// </summary>
public sealed class CourseEditHandler : IRequestHandler<CourseEditCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<CourseEditHandler> _logger;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTime _dateTime;

    public CourseEditHandler(
        IApplicationDbContext context,
        ILogger<CourseEditHandler> logger,
        ICurrentUserService currentUser,
        IDateTime dateTime)
    {
        _context = context;
        _logger = logger;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<Result> Handle(CourseEditCommand request, CancellationToken cancellationToken)
    {
        // Business logic from CourseController.Edit
        var result = new CourseEditResponseDto();

        if (id == null)
        {
            return Result.Success(StatusCode(HttpStatusCode.BadRequest));
        }
        Course course = await _context.Courses.FindAsync(id);
        if (course == null)
        {
            return Result.Failure("Not found");
        }
        result.DepartmentID = new SelectList(_context.Departments, "DepartmentID", "Name", course.DepartmentID);
        return Result.Success(course);
    }
}
