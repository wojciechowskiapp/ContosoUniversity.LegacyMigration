namespace ContosoUniversity.Application.Course.Queries;

using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;
using ContosoUniversity.Application.Common;
using ContosoUniversity.Application.Common.Interfaces;
using ContosoUniversity.Models;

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

    public CourseGetListHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public Task<Result> Handle(CourseGetListQuery request, CancellationToken cancellationToken)
    {
        // Business logic from CourseController.Index
        var courses = _context.Courses.Include(c => c.Department);
        return Result.Success(courses.ToList());
    }
}
