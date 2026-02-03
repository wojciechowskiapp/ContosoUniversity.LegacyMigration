using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using ContosoUniversity.DAL;
using ContosoUniversity.Models;
using X.PagedList;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using ContosoUniversity.Application.Common.Interfaces;
using ContosoUniversity.Application.Students.Queries;
using ContosoUniversity.Application.Students.Commands;

namespace ContosoUniversity.Controllers
{
    [Route("[controller]")]
    public class StudentsController : Controller
    {
        private readonly IMediator _mediator;
        private readonly SchoolContext _context;
        private readonly ILogger<StudentsController> _logger;
        public StudentsController(SchoolContext context, ILogger<StudentsController> logger, IMediator mediator)
        {
            _context = context;
            _logger = logger;
            _mediator = mediator;
        }
        [HttpGet]
        // GET: Students
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page)
        {
            var result = await _mediator.Send(new StudentsGetListQuery { SortOrder = sortOrder, CurrentFilter = currentFilter, SearchString = searchString, Page = page });
            return result.IsSuccess ? View(result.Value) : NotFound();
        }
        [HttpGet("{id}")]
        // GET: Students/Details/5
        public async Task<IActionResult> Details([FromRoute] int id)
        {
            var result = await _mediator.Send(new StudentsGetByIdQuery { Id = id });
            return result.IsSuccess ? View(result.Value) : NotFound();
        }
        [HttpPost]

        // GET: Students/Create
        public IActionResult Create()
        {
            return View();
        }
        // POST: Students/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind] Student student)
        {
            var result = await _mediator.Send(new StudentsCreateCommand { Student = student });
            return result.IsSuccess ? View(result.Value) : NotFound();
        }
        [HttpPut("{id}")]
        // GET: Students/Edit/5
        public async Task<IActionResult> Edit([FromRoute] int id)
        {
            var result = await _mediator.Send(new StudentsEditCommand { Id = id });
            return result.IsSuccess ? View(result.Value) : NotFound();
        }// POST: Students/Edit/5
         // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
         // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost, ActionName("Edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPost([FromRoute] int id)
        {
            var result = await _mediator.Send(new StudentsEditPostCommand { Id = id });
            return result.IsSuccess ? View(result.Value) : NotFound();
        }
        [HttpDelete("{id}")]
        // GET: Students/Delete/5
        public async Task<IActionResult> Delete([FromRoute] int id, bool saveChangesError)
        {
            var result = await _mediator.Send(new StudentsDeleteCommand { Id = id, SaveChangesError = saveChangesError });
            return result.IsSuccess ? View(result.Value) : NotFound();
        }// POST: Students/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var result = await _mediator.Send(new StudentsDeleteCommand { Id = id });
            return result.IsSuccess ? RedirectToAction("Index") : BadRequest();
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}