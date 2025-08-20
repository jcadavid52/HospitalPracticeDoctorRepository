using HospitalPracticeDoctor.Domain.Entities;

namespace HospitalPracticeDoctor.Domain.Ports
{
    public interface IDoctorRepository:IGenericRepository<Doctor>
    {
        Task<List<Doctor>> GetAllAsync();

        Task<List<Doctor>> GetPagedAsync(int page, int pageSize);

        Task<string?> GetDocumentAsync(string document);

        Task<string?> GetEmailAsync(string email);
    }
}
