namespace ContosoUniversity.Application.Students.Commands;

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ContosoUniversity.Application.Common;
using ContosoUniversity.Application.Common.Interfaces;
using ContosoUniversity.Models;

/// <summary>
/// Command for Create operation.
/// Generated with 85% confidence from StudentsController.Create.
/// </summary>
public record StudentsCreateCommand(Student Student) : IRequest<Result>;

/// <summary>
/// Handles the StudentsCreateCommand command.
/// </summary>
public sealed class StudentsCreateHandler : IRequestHandler<StudentsCreateCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public StudentsCreateHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(StudentsCreateCommand request, CancellationToken cancellationToken)
    {
        // Business logic from StudentsController.Create
        // TODO: Add validation (e.g., FluentValidation in request pipeline)
        try
        {
            await _context.Students.AddAsync(request.Student);
            await _context.SaveChangesAsync(cancellationToken);
            // TODO: Was RedirectToAction("Index") - use Result.Failure if this was error handling
            return Result.Success();
        }
        catch (DbUpdateException)
        {
            return Result.Failure("Unable to save changes. Try again, and if the problem persists see your system administrator.");
        }
        return Result.Success(request.Student);
    }
}
