using HospitalPracticeDoctor.Domain.Dtos;

namespace HospitalPracticeDoctor.Domain.Ports
{
    public interface IAccountHttpService
    {
        Task CreateAccountAsync(CreateAccountDto createAccountDto);
    }
}
