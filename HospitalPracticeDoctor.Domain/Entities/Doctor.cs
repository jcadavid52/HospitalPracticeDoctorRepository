using HospitalPracticeDoctor.Domain.Common;
using HospitalPracticeDoctor.Domain.ValueObjects.Doctor;

namespace HospitalPracticeDoctor.Domain.Entities
{
    public class Doctor: DomainEntity
    {
        public required string AccountId { get; init; }

        public required MedicalRecordNumber MedicalRecordNumber { get; init; }

        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

        public required Guid SpecialismId { get; init; }

        public Specialism Specialism { get; init; } = default!;
    }
}