using HospitalPracticeDoctor.Domain.Ports;
using HospitalPracticeDoctor.Infrastructure.DataSource;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;

namespace HospitalPracticeDoctor.ApiTests
{
    public class ApiApp<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
    {
        public static string PathApiDoctor { get; } = "/api/Doctor";
        public static string PathMicroAccount { get; } = "https://localhost:7123/api/Account";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<DataContext>));

                if (descriptor != null)
                    services.Remove(descriptor);

                services.AddScoped<IAccountHttpService, AccountHttpServiceFake>();


                services.AddDbContext<DataContext>(options =>
                {
                    options.UseInMemoryDatabase("InMemoryTestDb");
                });

                var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<DataContext>();
                db.Database.EnsureCreated();
            });
        }

        public static void GenerateAutorization(HttpClient client, string token)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        public static string GenerateJwtToken()
        {
            var lstRoles = new List<string> { "Usuario" };
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, "cc19164b-efcf-4d43-aebt-d2ab6430caaa"),
                new(ClaimTypes.Email, "correotests@gmail.com"),
                new(ClaimTypes.Name, "Usuario Test"),
            };

            foreach (var role in lstRoles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("clavesecreta123456*C45*loremIpsum2025"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "tuDominio.com",
                audience: "tuDominio.com",
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
