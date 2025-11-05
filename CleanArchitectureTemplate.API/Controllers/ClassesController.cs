using CleanArchitectureTemplate.Application.Commands;
using CleanArchitectureTemplate.Application.Dtos;
using CleanArchitectureTemplate.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitectureTemplate.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClassesController : ControllerBase
    {
        private readonly IMediator mediator;

        public ClassesController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        /// <summary>
        /// Creates new class.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> Create([FromBody] CreateClassCommand command)
        {
            var result = await mediator.Send(command);

            return CreatedAtAction(nameof(GetById), new { id = result }, command);
        }

        /// <summary>
        /// Gets class by id.
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var query = new GetClassByIdQuery { Id = id };
            var classDto = await mediator.Send(query);

            if (classDto == null)
            {
                return NotFound();
            }

            return Ok(classDto);
        }

        /// <summary>
        /// Gets a list of classes.
        /// </summary>
        [HttpGet()]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Get([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string searchTerm = "")
        {
            var query = new GetClassesQuery { PageNumber = pageNumber, PageSize = pageSize, SearchTerm = searchTerm };
            var classes = await mediator.Send(query);

            if (classes == null)
            {
                return Ok(new List<ClassDto>());
            }

            return Ok(classes);
        }
    }
}