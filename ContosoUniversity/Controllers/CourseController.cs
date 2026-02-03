using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ContosoUniversity.DAL;
using ContosoUniversity.Models;
using Microsoft.Extensions.Logging;
using ContosoUniversity.Application.Common.Interfaces;
using ContosoUniversity.Application.Course.Queries;
using System.Threading.Tasks;
using ContosoUniversity.Application.Course.Commands;

namespace ContosoUniversity.Controllers
{
    [Route("[controller]")]
    public class CourseController : Controller
    {
        private readonly IMediator _mediator;
        private readonly SchoolContext _context;
        private readonly ILogger<CourseController> _logger;
        public CourseController(SchoolContext context, ILogger<CourseController> logger, IMediator mediator)
        {
            _context = context;
            _logger = logger;
            _mediator = mediator;
        }
        [HttpGet]
        // GET: Course
        public async Task<IActionResult> Index()
        {
            var result = await _mediator.Send(new CourseGetListQuery());
            return result.IsSuccess ? View(result.Value) : NotFound();
        }
        [HttpGet("{id}")]
        // GET: Course/Details/5
        public async Task<IActionResult> Details([FromRoute] int id)
        {
            var result = await _mediator.Send(new CourseGetByIdQuery { Id = id });
            return result.IsSuccess ? View(result.Value) : NotFound();
        }
        [HttpPost]
        // GET: Course/Create
        public async Task<IActionResult> Create()
        {
            var result = await _mediator.Send(new CourseCreateCommand());
            return result.IsSuccess ? View(result.Value) : NotFound();
        }// POST: Course/Create
         // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
         // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind] Course course)
        {
            var result = await _mediator.Send(new CourseCreateCommand { Course = course });
            return result.IsSuccess ? View(result.Value) : NotFound();
        }
        [HttpPut("{id}")]
        // GET: Course/Edit/5
        public async Task<IActionResult> Edit([FromRoute] int id)
        {
            var result = await _mediator.Send(new CourseEditCommand { Id = id });
            return result.IsSuccess ? View(result.Value) : NotFound();
        }// POST: Course/Edit/5
         // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
         // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([Bind] Course course)
        {
            var result = await _mediator.Send(new CourseEditCommand { Course = course });
            return result.IsSuccess ? View(result.Value) : NotFound();
        }
        [HttpDelete("{id}")]
        // GET: Course/Delete/5
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var result = await _mediator.Send(new CourseDeleteCommand { Id = id });
            return result.IsSuccess ? View(result.Value) : NotFound();
        }// POST: Course/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id)
        {
            var result = await _mediator.Send(new CourseDeleteConfirmedCommand { Id = id });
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