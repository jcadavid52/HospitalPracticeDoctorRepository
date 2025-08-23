using HospitalPracticeDoctor.Domain.Dtos;
using HospitalPracticeDoctor.Domain.Ports;

namespace HospitalPracticeDoctor.ApiTests
{
    public class AccountHttpServiceFake : IAccountHttpService
    {
        public Task CreateAccountAsync(CreateAccountDto createAccountDto)
        {
            return Task.CompletedTask;
        }
    }
}
