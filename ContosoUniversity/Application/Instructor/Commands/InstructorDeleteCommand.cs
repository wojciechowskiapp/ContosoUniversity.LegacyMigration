namespace ContosoUniversity.Application.Instructor.Commands;

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ContosoUniversity.Application.Common;
using ContosoUniversity.Application.Common.Interfaces;
using ContosoUniversity.Models;

/// <summary>
/// Command for Delete operation.
/// Generated with 80% confidence from InstructorController.Delete.
/// </summary>
public record InstructorDeleteCommand(int? Id) : IRequest<Result>;

/// <summary>
/// Handles the InstructorDeleteCommand command.
/// </summary>
public sealed class InstructorDeleteHandler : IRequestHandler<InstructorDeleteCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public InstructorDeleteHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(InstructorDeleteCommand request, CancellationToken cancellationToken)
    {
        // Business logic from InstructorController.Delete
        if (request.Id == null)
        {
            return Result.Success(StatusCode(HttpStatusCode.BadRequest));
        }
        Instructor instructor = await _context.Instructors.FindAsync(request.Id);
        if (instructor == null)
        {
            return Result.Failure("Not found");
        }
        return Result.Success(instructor);
    }
}
