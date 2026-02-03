namespace ContosoUniversity.Application.Course.Commands;

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ContosoUniversity.Application.Common;
using ContosoUniversity.Application.Common.Interfaces;
using ContosoUniversity.Models;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc.Rendering;

/// <summary>
/// Command for Create operation.
/// Generated with 75% confidence from CourseController.Create.
/// </summary>
public record CourseCreateCommand(Course Course) : IRequest<Result>;

/// <summary>
/// Response DTO for CourseCreateCommand containing ViewBag/ViewData properties.
/// </summary>
public record CourseCreateResponseDto
{
    /// <summary>
    /// Gets or initializes DepartmentID.
    /// </summary>
    public IEnumerable<SelectListItem> DepartmentID { get; set; }

}

/// <summary>
/// Handles the CourseCreateCommand command.
/// TODO: Review implementation - generated with 75% confidence.
/// </summary>
public sealed class CourseCreateHandler : IRequestHandler<CourseCreateCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<CourseCreateHandler> _logger;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTime _dateTime;

    public CourseCreateHandler(
        IApplicationDbContext context,
        ILogger<CourseCreateHandler> logger,
        ICurrentUserService currentUser,
        IDateTime dateTime)
    {
        _context = context;
        _logger = logger;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<Result> Handle(CourseCreateCommand request, CancellationToken cancellationToken)
    {
        // Business logic from CourseController.Create
        var result = new CourseCreateResponseDto();

        // TODO: Add validation (e.g., FluentValidation in request pipeline)
        await _context.Courses.AddAsync(request.Course);
        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
