namespace ContosoUniversity.Application.Students.Commands;

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ContosoUniversity.Application.Common;
using ContosoUniversity.Application.Common.Interfaces;
using ContosoUniversity.Models;
using Microsoft.Extensions.Logging;

/// <summary>
/// Command for Edit operation.
/// Generated with 80% confidence from StudentsController.Edit.
/// </summary>
public record StudentsEditCommand(int? Id) : IRequest<Result>;

/// <summary>
/// Handles the StudentsEditCommand command.
/// </summary>
public sealed class StudentsEditHandler : IRequestHandler<StudentsEditCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<StudentsEditHandler> _logger;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTime _dateTime;

    public StudentsEditHandler(
        IApplicationDbContext context,
        ILogger<StudentsEditHandler> logger,
        ICurrentUserService currentUser,
        IDateTime dateTime)
    {
        _context = context;
        _logger = logger;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<Result> Handle(StudentsEditCommand request, CancellationToken cancellationToken)
    {
        // Business logic from StudentsController.Edit
        if (request.Id == null)
        {
            return Result.Success(StatusCode(HttpStatusCode.BadRequest));
        }
        Student student = await _context.Students.FindAsync(request.Id);
        if (student == null)
        {
            return Result.Failure("Not found");
        }
        return Result.Success(student);
    }
}
