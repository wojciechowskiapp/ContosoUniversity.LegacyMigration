namespace ContosoUniversity.Application.Course.Queries;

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
/// Generated with 80% confidence from CourseController.Details.
/// </summary>
public record CourseGetByIdQuery(int? Id) : IRequest<Result>;

/// <summary>
/// Handles the CourseGetByIdQuery query.
/// </summary>
public sealed class CourseGetByIdHandler : IRequestHandler<CourseGetByIdQuery, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<CourseGetByIdHandler> _logger;

    public CourseGetByIdHandler(IApplicationDbContext context, ILogger<CourseGetByIdHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result> Handle(CourseGetByIdQuery request, CancellationToken cancellationToken)
    {
        // Business logic from CourseController.Details
        if (request.Id == null)
        {
            return Result.Success(StatusCode(HttpStatusCode.BadRequest));
        }
        Course course = await _context.Courses.FindAsync(request.Id);
        if (course == null)
        {
            return Result.Failure("Not found");
        }
        return Result.Success(course);
    }
}
