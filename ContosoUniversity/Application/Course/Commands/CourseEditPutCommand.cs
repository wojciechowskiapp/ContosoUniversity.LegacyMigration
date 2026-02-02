namespace ContosoUniversity.Application.Course.Commands;

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ContosoUniversity.Application.Common;
using ContosoUniversity.Application.Common.Interfaces;
using ContosoUniversity.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

/// <summary>
/// Command for Edit operation.
/// Generated with 75% confidence from CourseController.Edit.
/// </summary>
public record CourseEditPutCommand(int? Id) : IRequest<Result>;

/// <summary>
/// Response DTO for CourseEditPutCommand containing ViewBag/ViewData properties.
/// </summary>
public record CourseEditPutResponseDto
{
    /// <summary>
    /// Gets or initializes DepartmentID.
    /// </summary>
    public IEnumerable<SelectListItem> DepartmentID { get; init; }

}

/// <summary>
/// Handles the CourseEditPutCommand command.
/// TODO: Review implementation - generated with 75% confidence.
/// </summary>
public sealed class CourseEditPutHandler : IRequestHandler<CourseEditPutCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public CourseEditPutHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(CourseEditPutCommand request, CancellationToken cancellationToken)
    {
        // Business logic from CourseController.Edit
        var result = new CourseEditPutResponseDto();

        if (request.Id == null)
        {
            return Result.Success(StatusCode(HttpStatusCode.BadRequest));
        }
        Course course = await _context.Courses.FindAsync(request.Id);
        if (course == null)
        {
            return Result.Failure("Not found");
        }
        result.DepartmentID = new SelectList(_context.Departments, "DepartmentID", "Name", course.DepartmentID);
        return Result.Success(course);
    }
}
