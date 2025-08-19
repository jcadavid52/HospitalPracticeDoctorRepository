using HospitalPracticeDoctor.Domain.Entities;
using HospitalPracticeDoctor.Domain.Ports;
using HospitalPracticeDoctor.Infrastructure.DataSource;
using Microsoft.EntityFrameworkCore;

namespace HospitalPracticeDoctor.Infrastructure.Adapters.DoctorAdapter
{
    [Repository]
    public class DoctorRepository(DataContext context) : GenericRepository<Doctor>(context), IDoctorRepository
    {
        public async Task<List<Doctor>> GetAllAsync() =>  await Query().ToListAsync();

        public Task<List<Doctor>> GetPagedAsync(int page, int pageSize)
        {
            return Query()
                .OrderBy(d => d.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}
