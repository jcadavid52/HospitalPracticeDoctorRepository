using System.Diagnostics.CodeAnalysis;

namespace HospitalPracticeDoctor.Domain.Dtos
{
    [ExcludeFromCodeCoverage]
    public record CreateAccountDto(
        string FullName,
        string Email,
        string Document,
        string DocumentType,
        string Password,
        string ConfirmPassword
    );
}
