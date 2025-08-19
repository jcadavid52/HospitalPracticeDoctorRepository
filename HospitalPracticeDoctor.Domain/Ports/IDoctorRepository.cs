using HospitalPracticeDoctor.Domain.Entities;

namespace HospitalPracticeDoctor.Domain.Ports
{
    public interface IDoctorRepository
    {
        Task<List<Doctor>> GetAllAsync();
        Task<List<Doctor>> GetPagedAsync(int page, int pageSize);
    }
}
