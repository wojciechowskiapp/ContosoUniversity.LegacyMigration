namespace ContosoUniversity.Application.Instructor.Commands;

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ContosoUniversity.Application.Common;
using ContosoUniversity.Application.Common.Interfaces;
using ContosoUniversity.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

/// <summary>
/// Command for Edit operation.
/// Generated with 75% confidence from InstructorController.Edit.
/// </summary>
public record InstructorEditCommand(Instructor Instructor) : IRequest<Result>;

/// <summary>
/// Response DTO for InstructorEditCommand containing ViewBag/ViewData properties.
/// </summary>
public record InstructorEditResponseDto
{
    /// <summary>
    /// Gets or initializes ID.
    /// </summary>
    public IEnumerable<SelectListItem> ID { get; init; }

}

/// <summary>
/// Handles the InstructorEditCommand command.
/// TODO: Review implementation - generated with 75% confidence.
/// </summary>
public sealed class InstructorEditHandler : IRequestHandler<InstructorEditCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public InstructorEditHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(InstructorEditCommand request, CancellationToken cancellationToken)
    {
        // Business logic from InstructorController.Edit
        var result = new InstructorEditResponseDto();

        if (id == null)
        {
            return Result.Success(StatusCode(HttpStatusCode.BadRequest));
        }
        Instructor instructor = await _context.Instructors.FindAsync(id);
        if (instructor == null)
        {
            return Result.Failure("Not found");
        }
        result.ID = new SelectList(_context.OfficeAssignments, "InstructorID", "Location", instructor.ID);
        return Result.Success(instructor);
    }
}
