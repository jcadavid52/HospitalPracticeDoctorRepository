using HospitalPracticeDoctor.Application.UseCases.Doctors.Add;
using HospitalPracticeDoctor.Application.UseCases.Doctors.Delete;
using HospitalPracticeDoctor.Application.UseCases.Doctors.GetAll;
using HospitalPracticeDoctor.Application.UseCases.Doctors.GetById;
using HospitalPracticeDoctor.Application.UseCases.Doctors.GetPaged;
using HospitalPracticeDoctor.Application.UseCases.Doctors.Update;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalPracticeDoctor.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController(IMediator mediator) : ControllerBase
    {
        [HttpGet("get-all")]
        [ProducesResponseType(typeof(GetAllResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllAsync()
        {
            var listDoctors = await mediator.Send(new GetAllQuery());

            return Ok(listDoctors);
        }

        [HttpGet("get-paged")]
        [ProducesResponseType(typeof(GetPagedResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPagedAsync([FromQuery] GetPagedQuery query)
        {
            var doctorsPaged = await mediator.Send(query);

            return Ok(doctorsPaged);
        }

        [HttpGet("get-by-id")]
        [ProducesResponseType(typeof(GetPagedResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByIdAsync([FromQuery] GetByIdQuery query)
        {
            var doctor = await mediator.Send(query);

            return Ok(doctor);
        }

        [HttpPost("add")]
        [Authorize]
        [ProducesResponseType(typeof(AddResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> AddAsync([FromBody] AddCommand command)
        {
            var resultAdd = await mediator.Send(command);

            return Created("",resultAdd);
        }

        [HttpPut("update/{id}")]
        [Authorize]
        [ProducesResponseType(typeof(Guid),StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> UpdateAsync(Guid id,[FromBody] UpdateCommand command)
        {
            command = command with { Id = id };

            var doctorId = await mediator.Send(command);

            return Ok(doctorId);
        }

        [HttpDelete("delete/{id}")]
        [Authorize]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var doctorId = await mediator.Send(new DeleteCommand() with { Id = id});
            return Ok(doctorId);
        }
    }
}
