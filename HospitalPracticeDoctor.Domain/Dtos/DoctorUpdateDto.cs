namespace HospitalPracticeDoctor.Domain.Dtos
{
    public record DoctorUpdateDto(
        Guid Id,
        string? Name,
        string? LastName,
        string? DocumentType,
        string? Document,
        string? Email,
        string? PhoneNumber,
        string? Address,
        DateOnly? BirthDate,
        Guid? SpecialismId
    );
}
