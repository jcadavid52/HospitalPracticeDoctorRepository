using HospitalPracticeDoctor.Application.UseCases.Doctors.Add;
using HospitalPracticeDoctor.Application.UseCases.Doctors.Update;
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

        public UpdateCommand UpdateCommand(Guid id)
        {
            return new UpdateCommand(
                _firstName,
                _lastName,
                _documentType,
                _document,
                _email,
                _phoneNumber,
                _address,
                _birthDate,
                _specialismId
            ) with { Id = id };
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
