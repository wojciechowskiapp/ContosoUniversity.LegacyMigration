namespace ContosoUniversity.Application.Home.Queries;

using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;
using ContosoUniversity.Application.Common;
using ContosoUniversity.Application.Common.Interfaces;
using ContosoUniversity.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

/// <summary>
/// Query for Contact operation.
/// Generated with 75% confidence from HomeController.Contact.
/// </summary>
public record HomeContactQuery : IRequest<Result>;

/// <summary>
/// Response DTO for HomeContactQuery containing ViewBag/ViewData properties.
/// </summary>
public record HomeContactResponseDto
{
    /// <summary>
    /// Gets or initializes Message.
    /// </summary>
    public string Message { get; init; }

}

/// <summary>
/// Handles the HomeContactQuery query.
/// TODO: Review implementation - generated with 75% confidence.
/// </summary>
public sealed class HomeContactHandler : IRequestHandler<HomeContactQuery, Result>
{
    private readonly IApplicationDbContext _context;

    public HomeContactHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public Task<Result> Handle(HomeContactQuery request, CancellationToken cancellationToken)
    {
        // Business logic from HomeController.Contact
        var result = new HomeContactResponseDto();

        result.Message = "Your contact page.";
        return Result.Success();
    }
}
