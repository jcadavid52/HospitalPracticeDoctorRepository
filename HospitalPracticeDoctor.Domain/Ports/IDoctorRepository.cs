using HospitalPracticeDoctor.Domain.Entities;

namespace HospitalPracticeDoctor.Domain.Ports
{
    public interface IDoctorRepository
    {
        Task<List<Doctor>> GetAllAsync();
    }
}
