namespace ContosoUniversity.Application.Students.Queries;

using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;
using ContosoUniversity.Application.Common;
using ContosoUniversity.Application.Common.Interfaces;
using ContosoUniversity.Models;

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

    public StudentsGetByIdHandler(IApplicationDbContext context)
    {
        _context = context;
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
