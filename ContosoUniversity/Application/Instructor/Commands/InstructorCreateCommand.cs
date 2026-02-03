namespace ContosoUniversity.Application.Instructor.Commands;

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ContosoUniversity.Application.Common;
using ContosoUniversity.Application.Common.Interfaces;
using ContosoUniversity.Models;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc.Rendering;

/// <summary>
/// Command for Create operation.
/// Generated with 75% confidence from InstructorController.Create.
/// </summary>
public record InstructorCreateCommand(Instructor Instructor) : IRequest<Result>;

/// <summary>
/// Response DTO for InstructorCreateCommand containing ViewBag/ViewData properties.
/// </summary>
public record InstructorCreateResponseDto
{
    /// <summary>
    /// Gets or initializes ID.
    /// </summary>
    public IEnumerable<SelectListItem> ID { get; set; }

}

/// <summary>
/// Handles the InstructorCreateCommand command.
/// TODO: Review implementation - generated with 75% confidence.
/// </summary>
public sealed class InstructorCreateHandler : IRequestHandler<InstructorCreateCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<InstructorCreateHandler> _logger;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTime _dateTime;

    public InstructorCreateHandler(
        IApplicationDbContext context,
        ILogger<InstructorCreateHandler> logger,
        ICurrentUserService currentUser,
        IDateTime dateTime)
    {
        _context = context;
        _logger = logger;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<Result> Handle(InstructorCreateCommand request, CancellationToken cancellationToken)
    {
        // Business logic from InstructorController.Create
        var result = new InstructorCreateResponseDto();

        // TODO: Add validation (e.g., FluentValidation in request pipeline)
        await _context.Instructors.AddAsync(request.Instructor);
        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
