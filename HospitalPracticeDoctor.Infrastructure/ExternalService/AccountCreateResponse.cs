using System.Diagnostics.CodeAnalysis;

namespace HospitalPracticeDoctor.Infrastructure.ExternalService
{
    [ExcludeFromCodeCoverage]
    public record AccountCreateResponse(Guid Id, string FullName, string Email);
}
