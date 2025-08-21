using HospitalPracticeDoctor.Domain.Common;
using HospitalPracticeDoctor.Domain.Exceptions;

namespace HospitalPracticeDoctor.DomainTests.Entity
{
    public class DoctorTests
    {
        private readonly DoctorDataBuilder _doctorDataBuilder;
        public DoctorTests()
        {
            _doctorDataBuilder = new DoctorDataBuilder();
        }

        [Fact]
        public void CreateDoctor_ValidData_ReturnsValidObject()
        {
            //Arrange
            var firstName = "Nombre válido";
            var lastName = "Apellido válido";
            var document = "14589633";
            var documentType = "CC";
            var email = "email@test.com";
            var phoneNumber = "3001234567";
            var address = "Dirección válida";
            var recordNumber = "1234567890";
            var age = 30;
            var birthDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-age));
            var specialism = new SpecialismDataBuilder().Build();

            //Act
            var doctor = _doctorDataBuilder
                            .WithFirstName(firstName)
                            .WithLastName(lastName)
                            .WithDocument(document)
                            .WithDocumentType(documentType)
                            .WithEmail(email)
                            .WithPhoneNumber(phoneNumber)
                            .WithAddress(address)
                            .WithBirthDate(birthDate)
                            .WithSpecialism(specialism)
                            .WithMedicalRecordNumber(recordNumber)
                            .Build();

            //Assert

            Assert.Equal(doctor.Name.Value, firstName);
            Assert.Equal(doctor.LastName.Value, lastName);
            Assert.Equal(doctor.Document.Value, document);
            Assert.Equal(doctor.Email.Value, email);
            Assert.Equal(doctor.PhoneNumber.Value, phoneNumber);
            Assert.Equal(doctor.Address.Value, address);
            Assert.Equal(doctor.Age.Value, age);
            Assert.Equal(doctor.Birthdate.Value, birthDate);
            Assert.Equal(doctor.DocumentType.Value, documentType);
            Assert.Equal(doctor.MedicalRecordNumber.Value, recordNumber);
            Assert.Equal(doctor.Specialism.Id, specialism.Id);
            Assert.Equal(doctor.Specialism.Name, specialism.Name);
        }

        [Theory]
        [InlineData("Name")]
        [InlineData("LastName")]
        [InlineData("Document")]
        [InlineData("Email")]
        [InlineData("PhoneNumber")]
        [InlineData("Address")]
        [InlineData("MedicalRecordNumber")]
        [InlineData("BirthDate")]
        public void CreateDoctor_ShouldThrowPropertieRequiredException_WhenPropertiesAreEmpty(string invalidPropertie)
        {
            // Arrange && Act
            switch (invalidPropertie)
            {
                case "Name":
                    _doctorDataBuilder.WithFirstName(string.Empty);
                    break;

                case "LastName":
                    _doctorDataBuilder.WithLastName(string.Empty);
                    break;

                case "PhoneNumber":
                    _doctorDataBuilder.WithPhoneNumber(string.Empty);
                    break;

                case "BirthDate":
                    _doctorDataBuilder.WithBirthDate(default);
                    break;

                case "MedicalRecordNumber":
                    _doctorDataBuilder.WithMedicalRecordNumber(string.Empty);
                    break;

                case "Address":
                    _doctorDataBuilder.WithAddress(string.Empty);
                    break;

                case "Email":
                    _doctorDataBuilder.WithEmail(string.Empty);
                    break;

                case "Document":
                    _doctorDataBuilder.WithDocument(string.Empty);
                    break;

            }

            //Assert
            Assert.Throws<PropertieRequiredException>(() =>
            {
                _doctorDataBuilder.Build();
            });
        }

        [Fact]
        public void CreateDoctor_ShouldThrowArgumentException_WhenDocumentTypeIsInvalid()
        {
            // Arrange Act &&
            _doctorDataBuilder.WithDocumentType("InvalidType");
            //Assert
            Assert.Throws<ArgumentException>(() =>
            {
                _doctorDataBuilder.Build();
            });
        }

        [Theory]
        [InlineData("Name")]
        [InlineData("LastName")]
        [InlineData("Document")]
        [InlineData("MedicalRecordNumber")]
        [InlineData("Email")]
        [InlineData("PhoneNumber")]
        [InlineData("Address")]
        public void CreateDoctor_ShouldThrowPropertieLengthException_WhenMinAndMaxLengthProperty(string invalidPropertie)
        {
            //Arrange && Act
            var doctorMaxLengthBuild = new DoctorDataBuilder();
            var doctorMinLengthBuild = new DoctorDataBuilder();

            switch (invalidPropertie)
            {
                case "Name":
                    doctorMinLengthBuild.WithFirstName("C");
                    doctorMaxLengthBuild.WithFirstName("Lorem ipsum dolor sit amet, consectetur adipiscing elit.");
                    break;

                case "LastName":
                    doctorMinLengthBuild.WithLastName("C");
                    doctorMaxLengthBuild.WithLastName("Lorem ipsum dolor sit amet, consectetur adipiscing elit.");
                    break;

                case "Document":
                    doctorMinLengthBuild.WithDocument("123");
                    doctorMaxLengthBuild.WithDocument("1234567890123456");
                    break;

                case "Email":
                    doctorMinLengthBuild.WithEmail("emai");
                    doctorMaxLengthBuild.WithEmail("Lorem ipsum dolor sit amet, consectetur adipiscing elit.");
                    break;

                case "PhoneNumber":
                    doctorMinLengthBuild.WithPhoneNumber("123456");
                    doctorMaxLengthBuild.WithPhoneNumber("12345678910");
                    break;

                case "Address":
                    doctorMinLengthBuild.WithAddress("add");
                    doctorMaxLengthBuild.WithAddress("Lorem ipsum dolor sit amet, consectetur adipiscing elit. Cras lacus urna, consequat ut mauris at.");
                    break;

                case "MedicalRecordNumber":
                    doctorMinLengthBuild.WithMedicalRecordNumber("123");
                    doctorMaxLengthBuild.WithMedicalRecordNumber("0123456789101112");
                    break;
            }

            // Assert
            Assert.Throws<PropertieLengthException>(() =>
            {
                doctorMinLengthBuild.Build();
            });

            Assert.Throws<PropertieLengthException>(() =>
            {
                doctorMaxLengthBuild.Build();
            });
        }

        [Theory]
        [InlineData("MedicalRecordNumber")]
        [InlineData("Document")]
        [InlineData("Email")]
        [InlineData("PhoneNumber")]
        public void CreateDoctor_ShouldThrowRegularExpressionsException_WhenPropertiesAreInvalid(string invalidPropertie)
        {
            //Arrange & Act
            switch (invalidPropertie)
            {
                case "Email":
                    _doctorDataBuilder.WithEmail("correoinvalido.com");
                    break;

                case "Document":
                    _doctorDataBuilder.WithDocument("1256587h");
                    break;

                case "PhoneNumber":
                    _doctorDataBuilder.WithPhoneNumber("3127u189x");
                    break;

                case "MedicalRecordNumber":
                    _doctorDataBuilder.WithPhoneNumber("156565l");
                    break;
            }

            //Assert
            Assert.Throws<RegularExpressionsException>(() =>
            {
                _doctorDataBuilder.Build();
            });
        }

        [Fact]
        public void CreateDoctor_WithAgeOutsideMinimal_ReturnsValidAgeRangeMessage()
        {
            //Arrange & Act
            var birthDate = DateOnly.FromDateTime(DateTime.UtcNow);

            var exception = Assert.Throws<PropertieLengthException>(() =>
            {
                _doctorDataBuilder.WithBirthDate(birthDate).Build();
            });

            var expectedMessage = $"La propiedad 'Age' debe tener entre {(int)DoctorPropertiesConfig.AgeMinimum} y {(int)DoctorPropertiesConfig.AgeMaximum}";

            //Assert
            Assert.Equal(expectedMessage, exception.Message);
        }

        [Fact]
        public void CreateDoctor_WithAgeOutsideMaximumReturnsValidAgeRangeMessage()
        {
            //Arrange
            var birthDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-(int)DoctorPropertiesConfig.AgeMaximum - 1));

            //Act
            var exception = Assert.Throws<PropertieLengthException>(() =>
            {
                _doctorDataBuilder.WithBirthDate(birthDate).Build();
            });

            var expectedMessage = $"La propiedad 'Age' debe tener entre {(int)DoctorPropertiesConfig.AgeMinimum} y {(int)DoctorPropertiesConfig.AgeMaximum}";

            //Assert
            Assert.Equal(expectedMessage, exception.Message);
        }
    }
}
