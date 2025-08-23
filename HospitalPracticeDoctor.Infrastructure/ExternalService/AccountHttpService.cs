using HospitalPracticeDoctor.Domain.Dtos;
using HospitalPracticeDoctor.Domain.Ports;
using Microsoft.AspNetCore.Http;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace HospitalPracticeDoctor.Infrastructure.ExternalService
{
    [ExcludeFromCodeCoverage]
    public class AccountHttpService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor) : IAccountHttpService
    {
        public async Task CreateAccountAsync(CreateAccountDto createAccountDto)
        {
            var token = httpContextAccessor.HttpContext?.Request.Headers["Authorization"].ToString();

            if (!string.IsNullOrEmpty(token))
            {
                httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token.Replace("Bearer ", ""));
            }

            var response = await httpClient.PostAsJsonAsync($"register-doctor", createAccountDto);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Error al registrar la cuenta en el micro de cuentas");
            }
        }
    }
}
