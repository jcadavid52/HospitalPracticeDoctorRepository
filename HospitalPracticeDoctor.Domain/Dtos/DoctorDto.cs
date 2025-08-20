using HospitalPracticeDoctor.Domain.Entities;

namespace HospitalPracticeDoctor.Domain.Dtos
{
    public record DoctorDto(
        Guid Id,
        string Name,
        string LastName,
        string Document,
        string DocumentType,
        string Email,
        string PhoneNumber,
        string Address,
        DateOnly BirthDate,
        int Age,
        string MedicalRecordNumber,
        SpecialismDto Specialism
        );
}
