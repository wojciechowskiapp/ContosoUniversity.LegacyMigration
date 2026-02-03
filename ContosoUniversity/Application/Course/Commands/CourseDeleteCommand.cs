namespace ContosoUniversity.Application.Course.Commands;

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ContosoUniversity.Application.Common;
using ContosoUniversity.Application.Common.Interfaces;
using ContosoUniversity.Models;
using Microsoft.Extensions.Logging;

/// <summary>
/// Command for Delete operation.
/// Generated with 80% confidence from CourseController.Delete.
/// </summary>
public record CourseDeleteCommand(int? Id) : IRequest<Result>;

/// <summary>
/// Handles the CourseDeleteCommand command.
/// </summary>
public sealed class CourseDeleteHandler : IRequestHandler<CourseDeleteCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<CourseDeleteHandler> _logger;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTime _dateTime;

    public CourseDeleteHandler(
        IApplicationDbContext context,
        ILogger<CourseDeleteHandler> logger,
        ICurrentUserService currentUser,
        IDateTime dateTime)
    {
        _context = context;
        _logger = logger;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<Result> Handle(CourseDeleteCommand request, CancellationToken cancellationToken)
    {
        // Business logic from CourseController.Delete
        if (request.Id == null)
        {
            return Result.Success(StatusCode(HttpStatusCode.BadRequest));
        }
        Course course = await _context.Courses.FindAsync(request.Id);
        if (course == null)
        {
            return Result.Failure("Not found");
        }
        return Result.Success(course);
    }
}
