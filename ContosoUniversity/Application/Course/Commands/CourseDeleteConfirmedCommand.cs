namespace ContosoUniversity.Application.Course.Commands;

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ContosoUniversity.Application.Common;
using ContosoUniversity.Application.Common.Interfaces;
using ContosoUniversity.Models;
using Microsoft.Extensions.Logging;

/// <summary>
/// Command for DeleteConfirmed operation.
/// </summary>
public record CourseDeleteConfirmedCommand(int Id) : IRequest<Result>;

/// <summary>
/// Handles the CourseDeleteConfirmedCommand command.
/// </summary>
public sealed class CourseDeleteConfirmedHandler : IRequestHandler<CourseDeleteConfirmedCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<CourseDeleteConfirmedHandler> _logger;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTime _dateTime;

    public CourseDeleteConfirmedHandler(
        IApplicationDbContext context,
        ILogger<CourseDeleteConfirmedHandler> logger,
        ICurrentUserService currentUser,
        IDateTime dateTime)
    {
        _context = context;
        _logger = logger;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<Result> Handle(CourseDeleteConfirmedCommand request, CancellationToken cancellationToken)
    {
        // Business logic from CourseController.DeleteConfirmed
        Course course = await _context.Courses.FindAsync(request.Id);
        _context.Courses.Remove(course);
        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
