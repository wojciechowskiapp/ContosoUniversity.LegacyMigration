namespace ContosoUniversity.Application.Home.Queries;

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
/// Query for About operation.
/// </summary>
public record HomeAboutQuery : IRequest<Result>;

/// <summary>
/// Handles the HomeAboutQuery query.
/// </summary>
public sealed class HomeAboutHandler : IRequestHandler<HomeAboutQuery, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<HomeAboutHandler> _logger;

    public HomeAboutHandler(IApplicationDbContext context, ILogger<HomeAboutHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result> Handle(HomeAboutQuery request, CancellationToken cancellationToken)
    {
        // Business logic from HomeController.About
        IQueryable<EnrollmentDataGroup> data = await from student in _context.Students
                                                     group student by student.EnrollmentDate into dataGroup
                                                     select new EnrollmentDataGroup()
                                                     {
                                                         EnrollmentDate = dataGroup.Key,
                                                         StudentCount = await dataGroup.CountAsync(cancellationToken)
                                                     };
        return Result.Success(data.ToList());
    }
}
