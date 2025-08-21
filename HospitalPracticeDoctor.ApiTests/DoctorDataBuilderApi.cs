using HospitalPracticeDoctor.Application.UseCases.Doctors.Add;
using HospitalPracticeDoctor.Domain.Entities;
using HospitalPracticeDoctor.Domain.ValueObjects.Doctor;

namespace HospitalPracticeDoctor.ApiTests
{
    public class DoctorDataBuilderApi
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
        private Specialism _specialism = new SpecialismDataBuilderApi().Build();

        public DoctorDataBuilderApi WithFirstName(string firstName)
        {
            _firstName = firstName;
            return this;
        }

        public DoctorDataBuilderApi WithLastName(string lastName)
        {
            _lastName = lastName;
            return this;
        }

        public DoctorDataBuilderApi WithDocument(string document)
        {
            _document = document;
            return this;
        }

        public DoctorDataBuilderApi WithDocumentType(string documentType)
        {
            _documentType = documentType;
            return this;
        }

        public DoctorDataBuilderApi WithPhoneNumber(string phoneNumber)
        {
            _phoneNumber = phoneNumber;
            return this;
        }

        public DoctorDataBuilderApi WithAddress(string address)
        {
            _address = address;
            return this;
        }

        public DoctorDataBuilderApi WithBirthDate(DateOnly birthDate)
        {
            _birthDate = birthDate;
            return this;
        }

        public DoctorDataBuilderApi WithMedicalRecordNumber(string medicalRecordNumber)
        {
            _medicalRecordNumber = medicalRecordNumber;
            return this;
        }

        public DoctorDataBuilderApi WithEmail(string email)
        {
            _email = email;
            return this;
        }

        public DoctorDataBuilderApi WithSpecialismId(Guid specialismId)
        {
            _specialismId = specialismId;
            return this;
        }

        public AddCommand AddDoctorCommand()
        {
            return new AddCommand(
                _firstName,
                _lastName,
                _document,
                _documentType,
                _email,
                _phoneNumber,
                _address,
                _birthDate,
                _medicalRecordNumber,
                _specialismId
                );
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
                SpecialismId = _specialismId
            };
        }
    }
}
