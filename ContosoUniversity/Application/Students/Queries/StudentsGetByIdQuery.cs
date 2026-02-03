namespace ContosoUniversity.Application.Students.Queries;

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
/// Generated with 80% confidence from StudentsController.Details.
/// </summary>
public record StudentsGetByIdQuery(int? Id) : IRequest<Result>;

/// <summary>
/// Handles the StudentsGetByIdQuery query.
/// </summary>
public sealed class StudentsGetByIdHandler : IRequestHandler<StudentsGetByIdQuery, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<StudentsGetByIdHandler> _logger;

    public StudentsGetByIdHandler(IApplicationDbContext context, ILogger<StudentsGetByIdHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result> Handle(StudentsGetByIdQuery request, CancellationToken cancellationToken)
    {
        // Business logic from StudentsController.Details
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
