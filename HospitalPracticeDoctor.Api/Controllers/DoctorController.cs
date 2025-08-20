using HospitalPracticeDoctor.Application.UseCases.Doctors.Add;
using HospitalPracticeDoctor.Application.UseCases.Doctors.GetPaged;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HospitalPracticeDoctor.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController(IMediator mediator) : ControllerBase
    {
        [HttpGet("get-all")]
        public async Task<IActionResult> GetAllAsync()
        {
            var listDoctors = await mediator.Send(new Application.UseCases.Doctors.GetAll.GetAllQuery());

            return Ok(listDoctors);
        }

        [HttpGet("get-paged")]
        public async Task<IActionResult> GetPagedAsync([FromQuery] GetPagedQuery query)
        {
            var doctorsPaged = await mediator.Send(query);

            return Ok(doctorsPaged);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddAsync([FromBody] AddCommand command)
        {
            var resultAdd = await mediator.Send(command);

            return Created("",resultAdd);
        }
    }
}
