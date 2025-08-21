using HospitalPracticeDoctor.Domain.Common;
using HospitalPracticeDoctor.Domain.ValueObjects.Doctor;

namespace HospitalPracticeDoctor.Domain.Entities
{
    public class Doctor: DomainEntity
    {
        public required Name Name { get; init; }

        public required LastName LastName { get; init; }

        public required Document Document { get; init; }

        public required DocumentType DocumentType { get; init; }

        public required Email Email { get; init; }

        public required PhoneNumber PhoneNumber { get; init; }

        public required Address Address { get; init; }

        public required Age Age { get; init; }

        public required BirthDate Birthdate { get; init; }

        public required MedicalRecordNumber MedicalRecordNumber { get; init; }

        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

        public required Guid SpecialismId { get; init; }

        public Specialism Specialism { get; init; } = default!;
    }
}