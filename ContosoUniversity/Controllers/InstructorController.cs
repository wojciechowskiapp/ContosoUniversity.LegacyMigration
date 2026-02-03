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
using ContosoUniversity.ViewModels;
using Microsoft.Extensions.Logging;
using ContosoUniversity.Application.Common.Interfaces;
using ContosoUniversity.Application.Instructor.Queries;
using System.Threading.Tasks;
using ContosoUniversity.Application.Instructor.Commands;

namespace ContosoUniversity.Controllers
{
    [Route("[controller]")]
    public class InstructorController : Controller
    {
        private readonly IMediator _mediator;
        private readonly SchoolContext _context;
        private readonly ILogger<InstructorController> _logger;
        public InstructorController(SchoolContext context, ILogger<InstructorController> logger, IMediator mediator)
        {
            _context = context;
            _logger = logger;
            _mediator = mediator;
        }
        [HttpGet("{id}")]
        // GET: Instructor
        public async Task<IActionResult> Index([FromRoute] int id, int courseID)
        {
            var result = await _mediator.Send(new InstructorGetListQuery { Id = id, CourseID = courseID });
            return result.IsSuccess ? View(result.Value) : NotFound();
        }
        [HttpGet("{id}")]
        // GET: Instructor/Details/5
        public async Task<IActionResult> Details([FromRoute] int id)
        {
            var result = await _mediator.Send(new InstructorGetByIdQuery { Id = id });
            return result.IsSuccess ? View(result.Value) : NotFound();
        }
        [HttpPost]
        // GET: Instructor/Create
        public async Task<IActionResult> Create()
        {
            var result = await _mediator.Send(new InstructorCreateCommand());
            return result.IsSuccess ? View(result.Value) : NotFound();
        }// POST: Instructor/Create
         // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
         // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind] Instructor instructor)
        {
            var result = await _mediator.Send(new InstructorCreateCommand { Instructor = instructor });
            return result.IsSuccess ? View(result.Value) : NotFound();
        }
        [HttpPut("{id}")]
        // GET: Instructor/Edit/5
        public async Task<IActionResult> Edit([FromRoute] int id)
        {
            var result = await _mediator.Send(new InstructorEditCommand { Id = id });
            return result.IsSuccess ? View(result.Value) : NotFound();
        }// POST: Instructor/Edit/5
         // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
         // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([Bind] Instructor instructor)
        {
            var result = await _mediator.Send(new InstructorEditCommand { Instructor = instructor });
            return result.IsSuccess ? View(result.Value) : NotFound();
        }
        [HttpDelete("{id}")]
        // GET: Instructor/Delete/5
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var result = await _mediator.Send(new InstructorDeleteCommand { Id = id });
            return result.IsSuccess ? View(result.Value) : NotFound();
        }// POST: Instructor/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id)
        {
            var result = await _mediator.Send(new InstructorDeleteConfirmedCommand { Id = id });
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