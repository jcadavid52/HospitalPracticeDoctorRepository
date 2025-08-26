using HospitalPracticeDoctor.Domain.Dtos;
using HospitalPracticeDoctor.Domain.Entities;
using HospitalPracticeDoctor.Domain.Ports;
using HospitalPracticeDoctor.Domain.ValueObjects.Doctor;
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

        public async Task<Doctor?> UpdateAsync(DoctorUpdateDto doctorEditDto)
        {
            var entityDoctor = await Query()
                               .FirstOrDefaultAsync(doctor =>
                               doctor.Id == doctorEditDto.Id);

            if (entityDoctor is null) return null;

            entityDoctor.Update(
                new Name(doctorEditDto.Name ?? entityDoctor.Name.Value),
                new LastName(doctorEditDto.LastName ?? entityDoctor.LastName.Value),
                new Document(doctorEditDto.Document ?? entityDoctor.Document.Value),
                DocumentType.From(doctorEditDto.DocumentType ?? entityDoctor.DocumentType.Value),
                new Email(doctorEditDto.Email ?? entityDoctor.Email.Value),
                new PhoneNumber(doctorEditDto.PhoneNumber ?? entityDoctor.PhoneNumber.Value),
                new Address(doctorEditDto.Address ?? entityDoctor.Address.Value),
                new BirthDate(doctorEditDto.BirthDate ?? entityDoctor.Birthdate.Value),
                doctorEditDto.SpecialismId ?? entityDoctor.SpecialismId
            );

            return entityDoctor;
        }
    }
}
