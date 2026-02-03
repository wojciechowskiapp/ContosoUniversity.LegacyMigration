namespace ContosoUniversity.Application.Students.Commands;

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ContosoUniversity.Application.Common;
using ContosoUniversity.Application.Common.Interfaces;
using ContosoUniversity.Models;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc.Rendering;

/// <summary>
/// Command for Delete operation.
/// Generated with 75% confidence from StudentsController.Delete.
/// </summary>
public record StudentsDeleteDeleteCommand(
    int? Id,
    bool? SaveChangesError
) : IRequest<Result>;

/// <summary>
/// Response DTO for StudentsDeleteDeleteCommand containing ViewBag/ViewData properties.
/// </summary>
public record StudentsDeleteDeleteResponseDto
{
    /// <summary>
    /// Gets or initializes ErrorMessage.
    /// </summary>
    public string ErrorMessage { get; set; }

}

/// <summary>
/// Handles the StudentsDeleteDeleteCommand command.
/// TODO: Review implementation - generated with 75% confidence.
/// </summary>
public sealed class StudentsDeleteDeleteHandler : IRequestHandler<StudentsDeleteDeleteCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<StudentsDeleteDeleteHandler> _logger;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTime _dateTime;

    public StudentsDeleteDeleteHandler(
        IApplicationDbContext context,
        ILogger<StudentsDeleteDeleteHandler> logger,
        ICurrentUserService currentUser,
        IDateTime dateTime)
    {
        _context = context;
        _logger = logger;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<Result> Handle(StudentsDeleteDeleteCommand request, CancellationToken cancellationToken)
    {
        // Business logic from StudentsController.Delete
        var result = new StudentsDeleteDeleteResponseDto();

        if (request.Id == null)
        {
            return Result.Success(StatusCode(HttpStatusCode.BadRequest));
        }
        if (request.SaveChangesError.GetValueOrDefault())
        {
            result.ErrorMessage = "Delete failed. Try again, and if the problem persists see your system administrator.";
        }
        Student student = await _context.Students.FindAsync(request.Id);
        if (student == null)
        {
            return Result.Failure("Not found");
        }
        return Result.Success(student);
    }
}
