using HospitalPracticeDoctor.Domain.Entities;
using HospitalPracticeDoctor.Domain.Ports;
using HospitalPracticeDoctor.Infrastructure.DataSource;
using Microsoft.EntityFrameworkCore;

namespace HospitalPracticeDoctor.Infrastructure.Adapters.DoctorAdapter
{
    [Repository]
    public class DoctorRepository(DataContext context) : GenericRepository<Doctor>(context), IDoctorRepository
    {
        public async Task<List<Doctor>> GetAllAsync() =>
            await Query()
            .Include(d => d.Specialism)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync();


        public async Task<List<Doctor>> GetPagedAsync(int page, int pageSize)
        {
            return await Query()
                .Include(d => d.Specialism)
                .OrderByDescending(d => d.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Doctor?> GetByIdAsync(Guid id)
        {
           return await Query()
                .Include(d => d.Specialism)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<string?> GetDocumentAsync(string document)
        {
            return await Query()
                .Where(d => d.Document.Value == document)
                .Select(d => d.Document.Value)
                .FirstOrDefaultAsync();
        }

        public async Task<string?> GetEmailAsync(string email)
        {
            return await Query()
                .Where(d => d.Email.Value == email)
                .Select(d => d.Email.Value)
                .FirstOrDefaultAsync();
        }

    }
}
