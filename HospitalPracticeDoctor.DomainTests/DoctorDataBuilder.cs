using HospitalPracticeDoctor.Domain.Entities;
using HospitalPracticeDoctor.Domain.ValueObjects.Doctor;

namespace HospitalPracticeDoctor.DomainTests
{
    public class DoctorDataBuilder
    {
        private string _firstName = "John";
        private string _lastName = "Doe";
        private string _document = "14565869";
        private string _documentType = DocumentType.Cedula.Value;
        private string _email = "emailtest@test.com";
        private DateOnly _birthDate = new(1993, 1, 1);
        private string _phoneNumber = "3129980909";
        private string _address = "calle 20 valida";
        private string _medicalRecordNumber = "1234567890";
        private Guid _specialismId = Guid.NewGuid();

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

        public DoctorDataBuilder WithSpecialismId(Guid specialismId)
        {
            _specialismId = specialismId;
            return this;
        }

        public Doctor Build()
        {
            return Doctor.Create(
                new Name(_firstName),
                new LastName(_lastName),
                new Document(_document),
                DocumentType.From(_documentType),
                new Email(_email),
                new PhoneNumber(_phoneNumber),
                new Address(_address),
                new BirthDate(_birthDate),
                new MedicalRecordNumber(_medicalRecordNumber),
                _specialismId
            );
        }
    }
}
