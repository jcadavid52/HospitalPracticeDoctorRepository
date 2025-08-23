using HospitalPracticeDoctor.Domain.Ports;
using HospitalPracticeDoctor.Infrastructure.Adapters;
using HospitalPracticeDoctor.Infrastructure.DataSource;
using HospitalPracticeDoctor.Infrastructure.ExternalService;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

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
            services.AddHttpClient<IAccountHttpService, AccountHttpService>(client =>
            {
                client.BaseAddress = new Uri(configuration["AccountsApi:BaseUrl"]!);
                client.Timeout = TimeSpan.FromSeconds(30);
            });

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = "tuDominio.com",
                    ValidAudience = "tuDominio.com",
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes("clavesecreta123456*C45*loremIpsum2025"))
                };
            });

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
