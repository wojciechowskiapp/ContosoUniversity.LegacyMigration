namespace ContosoUniversity.Application.Students.Commands;

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ContosoUniversity.Application.Common;
using ContosoUniversity.Application.Common.Interfaces;
using ContosoUniversity.Models;

/// <summary>
/// Command for Delete operation.
/// Generated with 85% confidence from StudentsController.Delete.
/// </summary>
public record StudentsDeleteCommand(int Id) : IRequest<Result>;

/// <summary>
/// Handles the StudentsDeleteCommand command.
/// </summary>
public sealed class StudentsDeleteHandler : IRequestHandler<StudentsDeleteCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public StudentsDeleteHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public Task<Result> Handle(StudentsDeleteCommand request, CancellationToken cancellationToken)
    {
        // Business logic from StudentsController.Delete
        try
        {
            Student student = _context.Students.FindAsync(request.Id);
            _context.Students.Remove(student);
            _context.SaveChangesAsync(cancellationToken);
        }
        catch (Exception)
        {
            //Log the error (uncomment dex variable name and add a line here to write a log.
            // TODO: Was RedirectToAction("Delete", new { request.Id = request.Id, saveChangesError = true }) - use Result.Failure if this was error handling
            return Result.Success();
        }
        return Result.Success();
    }
}
