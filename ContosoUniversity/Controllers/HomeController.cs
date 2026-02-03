using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ContosoUniversity.DAL;
using ContosoUniversity.ViewModels;
using Microsoft.Extensions.Logging;
using ContosoUniversity.Application.Common.Interfaces;
using ContosoUniversity.Application.Home.Queries;
using System.Threading.Tasks;

namespace ContosoUniversity.Controllers
{
    [Route("[controller]")]
    public class HomeController : Controller
    {
        private readonly IMediator _mediator;
        private readonly SchoolContext _context;
        private readonly ILogger<HomeController> _logger;
        public HomeController(SchoolContext context, ILogger<HomeController> logger, IMediator mediator)
        {
            _context = context;
            _logger = logger;
            _mediator = mediator;
        }
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> About()
        {
            var result = await _mediator.Send(new HomeAboutQuery());
            return result.IsSuccess ? View(result.Value) : NotFound();
        }
        [HttpGet]
        public async Task<IActionResult> Contact()
        {
            var result = await _mediator.Send(new HomeContactQuery());
            return result.IsSuccess ? View(result.Value) : NotFound();
        }
        protected override void Dispose(bool disposing)
        {
            _context.Dispose();
            base.Dispose(disposing);
        }
    }
}