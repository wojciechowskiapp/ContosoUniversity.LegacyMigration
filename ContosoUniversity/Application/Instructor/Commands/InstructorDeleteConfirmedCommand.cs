namespace ContosoUniversity.Application.Instructor.Commands;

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
public record InstructorDeleteConfirmedCommand(int Id) : IRequest<Result>;

/// <summary>
/// Handles the InstructorDeleteConfirmedCommand command.
/// </summary>
public sealed class InstructorDeleteConfirmedHandler : IRequestHandler<InstructorDeleteConfirmedCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<InstructorDeleteConfirmedHandler> _logger;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTime _dateTime;

    public InstructorDeleteConfirmedHandler(
        IApplicationDbContext context,
        ILogger<InstructorDeleteConfirmedHandler> logger,
        ICurrentUserService currentUser,
        IDateTime dateTime)
    {
        _context = context;
        _logger = logger;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<Result> Handle(InstructorDeleteConfirmedCommand request, CancellationToken cancellationToken)
    {
        // Business logic from InstructorController.DeleteConfirmed
        Instructor instructor = await _context.Instructors.FindAsync(request.Id);
        _context.Instructors.Remove(instructor);
        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
