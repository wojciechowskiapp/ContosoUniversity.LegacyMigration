namespace ContosoUniversity.Application.Students.Commands;

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ContosoUniversity.Application.Common;
using ContosoUniversity.Application.Common.Interfaces;
using ContosoUniversity.Models;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;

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
    private readonly ILogger<StudentsDeleteHandler> _logger;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTime _dateTime;

    public StudentsDeleteHandler(
        IApplicationDbContext context,
        ILogger<StudentsDeleteHandler> logger,
        ICurrentUserService currentUser,
        IDateTime dateTime)
    {
        _context = context;
        _logger = logger;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<Result> Handle(StudentsDeleteCommand request, CancellationToken cancellationToken)
    {
        // Business logic from StudentsController.Delete
        try
        {
            Student student = await _context.Students.FindAsync(request.Id);
            _context.Students.Remove(student);
            await _context.SaveChangesAsync(cancellationToken);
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
