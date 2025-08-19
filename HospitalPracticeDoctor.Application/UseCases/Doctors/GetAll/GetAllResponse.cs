using HospitalPracticeDoctor.Domain.Entities;

namespace HospitalPracticeDoctor.Application.UseCases.Doctors.GetAll
{
    public record GetAllResponse(List<Doctor> Doctors);
}
