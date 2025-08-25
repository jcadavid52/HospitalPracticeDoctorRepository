using HospitalPracticeDoctor.Domain.Entities;
using HospitalPracticeDoctor.Domain.Ports;
using HospitalPracticeDoctor.Infrastructure.DataSource;
using Microsoft.Extensions.DependencyInjection;

namespace HospitalPracticeDoctor.ApiTests
{
    public class DoctorSeedDatabaseMemory: ApiApp<Program>
    {
        private readonly DoctorDataBuilderApi _doctorDataBuilderApi;

        public DoctorSeedDatabaseMemory()
        {
            _doctorDataBuilderApi = new DoctorDataBuilderApi();
        }

        public async Task<Doctor> SeedDoctorDatabase(string email, string document,Guid specialismId)
        {
            var serviceCollection = GetServiceCollection();
            using var scope = serviceCollection.CreateScope();
            var doctorRepository = scope.ServiceProvider.GetRequiredService<IDoctorRepository>();
            var context = scope.ServiceProvider.GetRequiredService<DataContext>();

            var doctor = _doctorDataBuilderApi
                         .WithDocument(document)
                         .WithEmail(email)
                         .WithSpecialismId(specialismId)
                         .Build();

            await doctorRepository.AddAsync(doctor);
            var result = await context.SaveChangesAsync();

            return doctor;
        }

        private IServiceProvider GetServiceCollection()
        {
            return Services;
        }
    }
}
