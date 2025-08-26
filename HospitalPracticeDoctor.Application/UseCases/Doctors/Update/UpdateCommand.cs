using MediatR;
using System.Text.Json.Serialization;

namespace HospitalPracticeDoctor.Application.UseCases.Doctors.Update
{
    public record UpdateCommand(
        string? Name,
        string? LastName,
        string? DocumentType,
        string? Document,
        string? Email,
        string? PhoneNumber,
        string? Address,
        DateOnly? BirthDate,
        Guid? SpecialismId
    ) : IRequest<Guid>
    {
        [JsonIgnore]
        public Guid Id { get; init; }
    }
}
