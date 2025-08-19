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
    }
}
