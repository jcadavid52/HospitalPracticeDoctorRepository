using HospitalPracticeDoctor.Domain.Entities;
using HospitalPracticeDoctor.Domain.Ports;
using HospitalPracticeDoctor.Infrastructure.DataSource;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestPlatform.TestHost;

namespace HospitalPracticeDoctor.ApiTests
{
    public class SpecialismSeedDatabaseMemory: ApiApp<Program>
    {
        private readonly SpecialismDataBuilderApi _specialismDataBuilderApi;

        public SpecialismSeedDatabaseMemory()
        {
            _specialismDataBuilderApi = new SpecialismDataBuilderApi();
        }

        public async Task<Guid> SeedSpecialismDatabase(string name)
        {
            var serviceCollection = GetServiceCollection();
            using var scope = serviceCollection.CreateScope();
            var specialismRepository = scope.ServiceProvider
                                            .GetRequiredService<ISpecialismRepository>();

            var specialism = _specialismDataBuilderApi.WithName(name).Build();
            var context = scope.ServiceProvider.GetRequiredService<DataContext>();

            await specialismRepository.AddAsync(specialism);
            var result = await context.SaveChangesAsync();

            return specialism.Id;
        }

        private IServiceProvider GetServiceCollection()
        {
            return Services;
        }
    }
}
