namespace ContosoUniversity.Application.Students.Commands;

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ContosoUniversity.Application.Common;
using ContosoUniversity.Application.Common.Interfaces;
using ContosoUniversity.Models;

/// <summary>
/// Command for EditPost operation.
/// Generated with 80% confidence from StudentsController.EditPost.
/// </summary>
public record StudentsEditPostCommand(int? Id) : IRequest<Result>;

/// <summary>
/// Handles the StudentsEditPostCommand command.
/// </summary>
public sealed class StudentsEditPostHandler : IRequestHandler<StudentsEditPostCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public StudentsEditPostHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(StudentsEditPostCommand request, CancellationToken cancellationToken)
    {
        // Business logic from StudentsController.EditPost
        if (request.Id == null)
        {
            return Result.Success(StatusCode(HttpStatusCode.BadRequest));
        }
        var studentToUpdate = await _context.Students.FindAsync(request.Id);
        if (await TryUpdateModelAsync(studentToUpdate, "", new string[] { "LastName", "FirstMidName", "EnrollmentDate" }))
        {
            try
            {
                _context.SaveChangesAsync(cancellationToken);
                // TODO: Was RedirectToAction("Index") - use Result.Failure if this was error handling
                return Result.Success();
            }
            catch (DbUpdateException /* dex */)
            {
                //Log the error (uncomment dex variable name and add a line here to write a log.
                return Result.Failure("Unable to save changes. Try again, and if the problem persists, see your system administrator.");
            }
        }
        return Result.Success(studentToUpdate);
    }
}
