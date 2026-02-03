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
/// Query for Index operation.
/// </summary>
public record CourseGetListQuery : IRequest<Result>;

/// <summary>
/// Handles the CourseGetListQuery query.
/// </summary>
public sealed class CourseGetListHandler : IRequestHandler<CourseGetListQuery, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<CourseGetListHandler> _logger;

    public CourseGetListHandler(IApplicationDbContext context, ILogger<CourseGetListHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public Task<Result> Handle(CourseGetListQuery request, CancellationToken cancellationToken)
    {
        // Business logic from CourseController.Index
        var courses = _context.Courses.Include(c => c.Department);
        return Result.Success(courses.ToList());
    }
}
