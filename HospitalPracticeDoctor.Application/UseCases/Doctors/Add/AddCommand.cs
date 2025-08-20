using HospitalPracticeDoctor.Domain.Dtos;
using MediatR;

namespace HospitalPracticeDoctor.Application.UseCases.Doctors.Add
{
    public record AddCommand(
        string Name,
        string LastName,
        string Document,
        string DocumentType,
        string Email,
        string PhoneNumber,
        string Address,
        DateOnly BirthDate,
        string MedicalRecordNumber,
        Guid SpecialismId
        ) :IRequest<AddResponse>;
}
