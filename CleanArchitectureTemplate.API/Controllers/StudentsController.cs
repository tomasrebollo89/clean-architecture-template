using CleanArchitectureTemplate.Application.Commands;
using CleanArchitectureTemplate.Application.Dtos;
using CleanArchitectureTemplate.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitectureTemplate.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IMediator mediator;

        public StudentsController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        /// <summary>
        /// Creates new student.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> Create([FromBody] CreateStudentCommand command)
        {
            var result = await mediator.Send(command);

            return CreatedAtAction(nameof(GetById), new { id = result }, command);
        }

        /// <summary>
        /// Gets student by id.
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var query = new GetStudentByIdQuery { Id = id };
            var studentDto = await mediator.Send(query);

            if (studentDto == null)
            {
                return NotFound();
            }

            return Ok(studentDto);
        }

        /// <summary>
        /// Gets a list of students.
        /// </summary>
        [HttpGet()]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Get([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string searchTerm = "")
        {
            var query = new GetStudentsQuery { PageNumber = pageNumber, PageSize = pageSize, SearchTerm = searchTerm };
            var students = await mediator.Send(query);

            if (students == null)
            {
                return Ok(new List<StudentDto>());
            }

            return Ok(students);
        }
    }
}