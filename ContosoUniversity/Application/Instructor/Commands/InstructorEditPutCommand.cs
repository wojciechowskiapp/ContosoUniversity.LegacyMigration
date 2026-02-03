namespace ContosoUniversity.Application.Instructor.Commands;

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ContosoUniversity.Application.Common;
using ContosoUniversity.Application.Common.Interfaces;
using ContosoUniversity.Models;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Rendering;

/// <summary>
/// Command for Edit operation.
/// Generated with 75% confidence from InstructorController.Edit.
/// </summary>
public record InstructorEditPutCommand(int? Id) : IRequest<Result>;

/// <summary>
/// Response DTO for InstructorEditPutCommand containing ViewBag/ViewData properties.
/// </summary>
public record InstructorEditPutResponseDto
{
    /// <summary>
    /// Gets or initializes ID.
    /// </summary>
    public IEnumerable<SelectListItem> ID { get; set; }

}

/// <summary>
/// Handles the InstructorEditPutCommand command.
/// TODO: Review implementation - generated with 75% confidence.
/// </summary>
public sealed class InstructorEditPutHandler : IRequestHandler<InstructorEditPutCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<InstructorEditPutHandler> _logger;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTime _dateTime;

    public InstructorEditPutHandler(
        IApplicationDbContext context,
        ILogger<InstructorEditPutHandler> logger,
        ICurrentUserService currentUser,
        IDateTime dateTime)
    {
        _context = context;
        _logger = logger;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<Result> Handle(InstructorEditPutCommand request, CancellationToken cancellationToken)
    {
        // Business logic from InstructorController.Edit
        var result = new InstructorEditPutResponseDto();

        if (request.Id == null)
        {
            return Result.Success(StatusCode(HttpStatusCode.BadRequest));
        }
        Instructor instructor = await _context.Instructors.FindAsync(request.Id);
        if (instructor == null)
        {
            return Result.Failure("Not found");
        }
        result.ID = new SelectList(_context.OfficeAssignments, "InstructorID", "Location", instructor.ID);
        return Result.Success(instructor);
    }
}
