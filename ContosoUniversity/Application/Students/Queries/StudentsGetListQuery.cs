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
using Microsoft.AspNetCore.Mvc.Rendering;

/// <summary>
/// Query for Index operation.
/// Generated with 75% confidence from StudentsController.Index.
/// </summary>
public record StudentsGetListQuery(
    string SortOrder,
    string CurrentFilter,
    string SearchString,
    int? Page
) : IRequest<Result>;

/// <summary>
/// Response DTO for StudentsGetListQuery containing ViewBag/ViewData properties.
/// </summary>
public record StudentsGetListResponseDto
{
    /// <summary>
    /// Gets or initializes Currentsort.
    /// TODO: Review type inference - assigned value: sortOrder
    /// </summary>
    public object? Currentsort { get; set; }

    /// <summary>
    /// Gets or initializes NameSortParm.
    /// TODO: Review type inference - assigned value: String.IsNullOrEmpty(sortOrder) ? &quot;name_desc&quot; : &quot;&quot;
    /// </summary>
    public object? NameSortParm { get; set; }

    /// <summary>
    /// Gets or initializes DateSortParm.
    /// TODO: Review type inference - assigned value: sortOrder == &quot;Date&quot; ? &quot;date_desc&quot; : &quot;Date&quot;
    /// </summary>
    public object? DateSortParm { get; set; }

    /// <summary>
    /// Gets or initializes CurrentFilter.
    /// TODO: Review type inference - assigned value: searchString
    /// </summary>
    public object? CurrentFilter { get; set; }

}

/// <summary>
/// Handles the StudentsGetListQuery query.
/// TODO: Review implementation - generated with 75% confidence.
/// </summary>
public sealed class StudentsGetListHandler : IRequestHandler<StudentsGetListQuery, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<StudentsGetListHandler> _logger;

    public StudentsGetListHandler(IApplicationDbContext context, ILogger<StudentsGetListHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public Task<Result> Handle(StudentsGetListQuery request, CancellationToken cancellationToken)
    {
        // Business logic from StudentsController.Index
        var result = new StudentsGetListResponseDto();

        result.Currentsort = request.SortOrder;
        result.NameSortParm = String.IsNullOrEmpty(request.SortOrder) ? "name_desc" : "";
        result.DateSortParm = request.SortOrder == "Date" ? "date_desc" : "Date";
        if (request.SearchString != null)
        {
            request.Page = 1;
        }
        else
        {
            request.SearchString = request.CurrentFilter;
        }
        result.CurrentFilter = request.SearchString;
        var students =
        from s in _context.Students
        select s;
        if (!string.IsNullOrEmpty(request.SearchString))
        {
            students = students.Where(s => s.LastName.Contains(request.SearchString) || s.FirstMidName.Contains(request.SearchString));
        }
        switch (request.SortOrder)
        {
            case "name_desc":
                students = students.OrderByDescending(s => s.LastName);
                break;
            case "Date":
                students = students.OrderBy(s => s.EnrollmentDate);
                break;
            case "date_desc":
                students = students.OrderByDescending(s => s.EnrollmentDate);
                break;
            default:
                students = students.OrderBy(s => s.LastName);
                break;
        }
        int pageSize = 3;
        int pageNumber = (request.Page ?? 1);
        return Result.Success(students.ToPagedList(pageNumber, pageSize));
    }
}
