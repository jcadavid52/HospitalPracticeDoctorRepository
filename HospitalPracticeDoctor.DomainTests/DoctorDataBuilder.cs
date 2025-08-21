using HospitalPracticeDoctor.Domain.Entities;
using HospitalPracticeDoctor.Domain.ValueObjects.Doctor;

namespace HospitalPracticeDoctor.DomainTests
{
    public class DoctorDataBuilder
    {
        private Guid _id = Guid.NewGuid();
        private string _firstName = "John";
        private string _lastName = "Doe";
        private string _document = "14565869";
        private string _documentType = DocumentType.Cedula.Value;
        private string _email = "emailtest@test.com";
        private DateOnly _birthDate = new(1993, 1, 1);
        private string _phoneNumber = "3129980909";
        private string _address = "calle 20 valida";
        private string _medicalRecordNumber = "1234567890";
        private Specialism _specialism = new SpecialismDataBuilder().Build();

        public DoctorDataBuilder WithFirstName(string firstName)
        {
            _firstName = firstName;
            return this;
        }

        public DoctorDataBuilder WithLastName(string lastName)
        {
            _lastName = lastName;
            return this;
        }

        public DoctorDataBuilder WithDocument(string document)
        {
            _document = document;
            return this;
        }

        public DoctorDataBuilder WithDocumentType(string documentType)
        {
            _documentType = documentType;
            return this;
        }

        public DoctorDataBuilder WithPhoneNumber(string phoneNumber)
        {
            _phoneNumber = phoneNumber;
            return this;
        }

        public DoctorDataBuilder WithAddress(string address)
        {
            _address = address;
            return this;
        }

        public DoctorDataBuilder WithBirthDate(DateOnly birthDate)
        {
            _birthDate = birthDate;
            return this;
        }

        public DoctorDataBuilder WithMedicalRecordNumber(string medicalRecordNumber)
        {
            _medicalRecordNumber = medicalRecordNumber;
            return this;
        }

        public DoctorDataBuilder WithEmail(string email)
        {
            _email = email;
            return this;
        }

        public DoctorDataBuilder WithSpecialism(Specialism specialism)
        {
            _specialism = specialism;
            return this;
        }

        public Doctor Build()
        {
            return new Doctor
            {
                Name = new Name(_firstName),
                LastName = new LastName(_lastName),
                Document = new Document(_document),
                DocumentType = DocumentType.From(_documentType),
                Email = new Email(_email),
                PhoneNumber = new PhoneNumber(_phoneNumber),
                Address = new Address(_address),
                Birthdate = new BirthDate(_birthDate),
                Age = new Age(new BirthDate(_birthDate).GetAge()),
                MedicalRecordNumber = new MedicalRecordNumber(_medicalRecordNumber),
                SpecialismId = _specialism.Id,
                Specialism = _specialism,
            };
        }
    }
}
