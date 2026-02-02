namespace ContosoUniversity.Application.Instructor.Commands;

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ContosoUniversity.Application.Common;
using ContosoUniversity.Application.Common.Interfaces;
using ContosoUniversity.Models;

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

    public InstructorDeleteConfirmedHandler(IApplicationDbContext context)
    {
        _context = context;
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
