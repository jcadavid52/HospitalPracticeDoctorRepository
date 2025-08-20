namespace HospitalPracticeDoctor.Application.UseCases.Doctors.Add
{
    public record AddResponse(
        Guid Id,
        string FullName,
        string Document,
        string DocumentType,
        string Email,
        string PhoneNumber,
        string Address,
        DateOnly BirthDate,
        int Age,
        string MedicalRecordNumber,
        Guid SpecialismId
    );
}
