using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;

namespace HospitalPracticeDoctor.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddMediatR(configuration =>
            {
                configuration.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
            });

            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

            var applicationServices = AppDomain.CurrentDomain.GetAssemblies()
             .Where(assembly =>
             {
                 return assembly.FullName is null || assembly.FullName.Contains("Application", StringComparison.InvariantCulture);
             })
             .SelectMany(s => s.GetTypes())
             .Where(p => p.CustomAttributes.Any(x => x.AttributeType == typeof(ApplicationServiceAttribute)));

            foreach (var service in applicationServices)
            {
                services.AddTransient(service);
            }

            services.AddFluentValidationAutoValidation();
            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

            return services;
        }
    }
}
