namespace ContosoUniversity.Application.Instructor.Queries;

using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;
using ContosoUniversity.Application.Common;
using ContosoUniversity.Application.Common.Interfaces;
using ContosoUniversity.Application.Common.Extensions;
using ContosoUniversity.Models;
using Microsoft.Extensions.Logging;

/// <summary>
/// Query for Details operation.
/// Generated with 80% confidence from InstructorController.Details.
/// </summary>
public record InstructorGetByIdQuery(int? Id) : IRequest<Result>;

/// <summary>
/// Handles the InstructorGetByIdQuery query.
/// </summary>
public sealed class InstructorGetByIdHandler : IRequestHandler<InstructorGetByIdQuery, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<InstructorGetByIdHandler> _logger;

    public InstructorGetByIdHandler(IApplicationDbContext context, ILogger<InstructorGetByIdHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result> Handle(InstructorGetByIdQuery request, CancellationToken cancellationToken)
    {
        // Business logic from InstructorController.Details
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
