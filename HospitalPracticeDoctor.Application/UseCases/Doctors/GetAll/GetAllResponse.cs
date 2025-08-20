using HospitalPracticeDoctor.Domain.Dtos;

namespace HospitalPracticeDoctor.Application.UseCases.Doctors.GetAll
{
    public record GetAllResponse(List<DoctorDto> Doctors);
}
