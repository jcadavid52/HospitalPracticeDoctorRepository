using HospitalPracticeDoctor.Domain.Common;
using HospitalPracticeDoctor.Domain.ValueObjects.Doctor;
using System.Runtime.CompilerServices;

namespace HospitalPracticeDoctor.Domain.Entities
{
    public class Doctor: DomainEntity
    {
        private Doctor() { }

        private Doctor(
            Name name,
            LastName lastName,
            Document document,
            DocumentType documentType,
            Email email,
            PhoneNumber phoneNumber,
            Address address,
            Age age,
            BirthDate birthdate,
            MedicalRecordNumber medicalRecordNumber,
            Guid specialismId
            )
        {
            Name = name;
            LastName = lastName;
            Document = document;
            DocumentType = documentType;
            Email = email;
            PhoneNumber = phoneNumber;
            Address = address;
            Age = age;
            Birthdate = birthdate;
            MedicalRecordNumber = medicalRecordNumber;
            SpecialismId = specialismId;
        }

        public Name Name { get; private set; } = default!;

        public LastName LastName { get; private set; } = default!;

        public Document Document { get; private set; } = default!;

        public DocumentType DocumentType { get; private set; } = default!;

        public Email Email { get; private set; } = default!;

        public PhoneNumber PhoneNumber { get; private set; } = default!;

        public Address Address { get; private set; } = default!;

        public Age Age { get; private set; } = default!;

        public BirthDate Birthdate { get; private set; } = default!;

        public MedicalRecordNumber MedicalRecordNumber { get; private set; } = default!;

        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

        public Guid SpecialismId { get; private set; }

        public Specialism Specialism { get; private set; } = default!;

        public void Update(
            Name name,
            LastName lastName,
            Document document,
            DocumentType documentType,
            Email email,
            PhoneNumber phoneNumber,
            Address address,
            BirthDate birthdate,
            Guid specialismId
            )
        {

            var calculateAge = new BirthDate(birthdate.Value).GetAge();

            Name = name;
            LastName = lastName;
            Document = document;
            DocumentType = documentType;
            Email = email;
            PhoneNumber = phoneNumber;
            Address = address;
            Age = new Age(calculateAge);
            Birthdate = birthdate;
            SpecialismId = specialismId;
        }

        public static Doctor Create(
            Name name,
            LastName lastName,
            Document document,
            DocumentType documentType,
            Email email,
            PhoneNumber phoneNumber,
            Address address,
            BirthDate birthdate,
            MedicalRecordNumber medicalRecordNumber,
            Guid specialismId
            )
        {
            var calculateAge = new BirthDate(birthdate.Value).GetAge();
            return new Doctor(
                name,
                lastName,
                document,
                documentType,
                email,
                phoneNumber,
                address,
                new Age(calculateAge),
                birthdate,
                medicalRecordNumber,
                specialismId);
        }
    }
}