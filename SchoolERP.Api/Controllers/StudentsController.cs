using MediatR;
using Microsoft.AspNetCore.Mvc;
using SchoolERP.Api.Common.Models;
using SchoolERP.Api.Models.Students;
using SchoolERP.Application.Common.Pagination;
using SchoolERP.Application.Features.Students.Commands.CreateStudent;
using SchoolERP.Application.Features.Students.DTOs;
using SchoolERP.Application.Features.Students.Queries.GetStudentById;
using SchoolERP.Application.Features.Students.Queries.GetStudentsAdvanced;

namespace SchoolERP.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [ApiExplorerSettings(GroupName = "Students")]
    public class StudentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StudentsController(IMediator mediator)
        {
                _mediator = mediator;
        }

        /// <summary>
        /// Creates a new student record.
        /// </summary>
        /// <param name="request">Student creation request model.</param>
        /// <returns>Created student result with generated ID.</returns>
        /// <response code="201">Student created successfully.</response>
        /// <response code="400">Validation error.</response>
        [HttpPost]
        [ProducesResponseType(typeof(CreateStudentResult), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CreateStudentResult>> CreateStudent(
            [FromBody] CreateStudentRequest request)
        {
            var command = new CreateStudentCommand(
                new PersonalInfoInput(
                    request.FirstName,
                    request.LastName,
                    request.DateOfBirth,
                    request.Gender),

                new ContactInfoInput(
                    request.Email,
                    request.Phone),

                new GuardianInfoInput(
                    request.FatherName,
                    request.MotherName,
                    request.GuardianPhone),

                new AcademicInfoInput(
                    request.RollNumber,
                    request.GradeLevel),

                new AddressInput(
                    request.Street,
                    request.City,
                    request.State,
                    request.ZipCode)
            );

            var result = await _mediator.Send(command);

            return CreatedAtAction(nameof(GetStudentById),
                new { id = result.Id },
                result);
        }

        /// <summary>
        /// Retrieves a student by ID.
        /// </summary>
        /// <param name="id">Student unique identifier.</param>
        /// <returns>A Student DTO.</returns>
        /// <response code="200">Student found.</response>
        /// <response code="404">Student not found.</response>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(StudentDto), 200)]
        [ProducesResponseType(typeof(ErrorResponse), 404)]
        public async Task<ActionResult<StudentDto>> GetStudentById(Guid id)
        {
            var query = new GetStudentByIdQuery(id);
            var result = await _mediator.Send(query);

            if (result == null)
                return NotFound(); // handled by middleware

            return Ok(result);
        }

        /// <summary>
        /// Retrieves students with filtering, sorting and pagination.
        /// </summary>
        /// <param name="request">Query filters and pagination settings.</param>
        /// <returns>Paged list of students.</returns>
        /// <response code="200">List returned successfully.</response>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<StudentDto>), 200)]
        public async Task<ActionResult<PagedResult<StudentDto>>> GetStudents(
            [FromQuery] StudentFilterRequest request)
        {
            var query = new GetStudentsAdvancedQuery
            {
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,

                Filters = new QueryFilters
                {
                    Search = request.Search,
                    Gender = request.Gender,
                    GradeLevel = request.GradeLevel,
                    City = request.City,
                    State = request.State
                },

                Sort = new SortOptions
                {
                    SortBy = request.SortBy,
                    Desc = request.Desc
                }
            };

            var result = await _mediator.Send(query);

            return Ok(result);
        }
    }
}
