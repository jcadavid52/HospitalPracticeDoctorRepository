using HospitalPracticeDoctor.Domain.Ports;
using HospitalPracticeDoctor.Infrastructure.Adapters;
using HospitalPracticeDoctor.Infrastructure.DataSource;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HospitalPracticeDoctor.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration
            )
        {
            services.AddTransient(typeof(IUnitOfWork), typeof(UnitOfWork));

            var connectionString = configuration.GetConnectionString("db")
             ?? throw new ArgumentNullException(nameof(configuration));

            services.AddDbContext<DataContext>(options => options.UseSqlServer(connectionString));

            var _repositories = AppDomain.CurrentDomain.GetAssemblies()
           .Where(assembly =>
           {
               return assembly.FullName is null || assembly.FullName.Contains("Infrastructure", StringComparison.OrdinalIgnoreCase);
           })
           .SelectMany(assembly => assembly.GetTypes())
           .Where(type => type.CustomAttributes.Any(attribute => attribute.AttributeType == typeof(RepositoryAttribute)));

            foreach (var repository in _repositories)
            {
                foreach (var typeInterface in repository.GetInterfaces())
                {
                    services.AddTransient(typeInterface, repository);
                }
            }

            return services;
        }
    }
}
