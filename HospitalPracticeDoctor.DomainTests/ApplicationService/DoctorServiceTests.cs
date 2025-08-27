using HospitalPracticeDoctor.Application.Services;
using HospitalPracticeDoctor.Domain.Entities;
using HospitalPracticeDoctor.Domain.Exceptions;
using HospitalPracticeDoctor.Domain.Ports;
using NSubstitute;

namespace HospitalPracticeDoctor.DomainTests.ApplicationService
{
    public class DoctorServiceTests
    {
        private readonly DoctorService _doctorService;
        private readonly IDoctorRepository _doctorRepositoryMock;
        private readonly DoctorDataBuilder _doctorDataBuilder;

        public DoctorServiceTests()
        {
            _doctorRepositoryMock = Substitute.For<IDoctorRepository>();
            _doctorService = new DoctorService(_doctorRepositoryMock);
            _doctorDataBuilder = new DoctorDataBuilder();
        }

        [Fact]
        public async Task ValidateRegisterDocumentDuplicate_ShouldThrowDuplicateRegisterException_WhenDocumentResulNotIsNull()
        {
            //Arrange
            var document = "1545454";

            //Act
            _doctorRepositoryMock.GetDocumentAsync(document).Returns(document);

            //Assert
            await Assert.ThrowsAsync<DuplicateRegisterException>(() =>
             _doctorService.ValidateRegisterDocumentDuplicate(document)
            );
        }

        [Fact]
        public async Task ValidateRegisterDocumentDuplicate_ShouldNotThrowDuplicateRegisterException_WhenDocumentResulIsNull()
        {
            //Arrange
            var document = "1545454";

            //Act
            _doctorRepositoryMock.GetDocumentAsync(document).Returns((string)null!);
            var exception = await Record.ExceptionAsync(() => _doctorService.ValidateRegisterDocumentDuplicate(document));

            //Assert
            Assert.Null(exception);
        }

        [Fact]
        public async Task ValidateRegisterEmailDuplicate_ShouldThrowDuplicateRegisterException_WhenEmailResulNotIsNull()
        {
            //Arrange
            var email = "emailtest@test.com";

            //Act
            _doctorRepositoryMock.GetEmailAsync(email).Returns(email);

            //Assert
            await Assert.ThrowsAsync<DuplicateRegisterException>(() =>
             _doctorService.ValidateRegisterEmailDuplicate(email)
            );
        }

        [Fact]
        public async Task ValidateRegisterEmailDuplicate_ShouldNotThrowDuplicateRegisterException_WhenEmailResulIsNull()
        {
            //Arrange
            var email = "emailtest@test.com";

            //Act
            _doctorRepositoryMock.GetEmailAsync(email).Returns((string)null!);
            var exception = await Record.ExceptionAsync(() => _doctorService.ValidateRegisterEmailDuplicate(email));

            //Assert
            Assert.Null(exception);
        }

        [Fact]
        public async Task ValidateUpdateDocumentDuplicate_ShouldThrowDuplicateRegisterException_WhenDocumentResulNotIsNullAndIsEqualToDocumentExpected()
        {
            //Arrange
            var documentExpected = "1545454";
            var id = Guid.NewGuid();
            var doctor = _doctorDataBuilder
                          .WithDocument("45454654")
                          .Build();

            //Act
            _doctorRepositoryMock.GetDocumentAsync(documentExpected).Returns(documentExpected);
            _doctorRepositoryMock.GetByIdAsync(id).Returns(doctor);

            //Assert
            await Assert.ThrowsAsync<DuplicateRegisterException>(() =>
             _doctorService.ValidateUpdateDocumentDuplicate(documentExpected, id)
            );
        }

        [Fact]
        public async Task ValidateUpdateDocumentDuplicate_ShouldNotThrowDuplicateRegisterException_WhenDocumentResulIsNull()
        {
            //Arrange
            var document = "1545454";
            var id = Guid.NewGuid();

            //Act
            _doctorRepositoryMock.GetDocumentAsync(document).Returns((string)null!);
            var exception = await Record.ExceptionAsync(() => _doctorService.ValidateUpdateDocumentDuplicate(document,id));

            //Assert
            Assert.Null(exception);
        }

        [Fact]
        public async Task ValidateUpdateDocumentDuplicate_ShouldNotThrowDuplicateRegisterException_WhenDocumentResulNotIsNullAndIsEqualToDocumentExpected()
        {
            //Arrange
            var documentExpected = "1545454";
            var id = Guid.NewGuid();
            var doctor = _doctorDataBuilder
                          .WithDocument(documentExpected)
                          .Build();
            //Act
            _doctorRepositoryMock.GetDocumentAsync(documentExpected).Returns(documentExpected);
            _doctorRepositoryMock.GetByIdAsync(id).Returns(doctor);
            var exception = await Record.ExceptionAsync(() => _doctorService.ValidateUpdateDocumentDuplicate(documentExpected, id));
            //Assert
            Assert.Null(exception);
        }

        [Fact]
        public async Task ValidateUpdateDocumentDuplicate_ShouldNotThrowDuplicateRegisterException_WhenDocumentResulNotIsNullAndDoctorResultIsNull()
        {
            //Arrange
            var documentExpected = "1545454";
            var id = Guid.NewGuid();
           
            //Act
            _doctorRepositoryMock.GetDocumentAsync(documentExpected).Returns(documentExpected);
            _doctorRepositoryMock.GetByIdAsync(id).Returns((Doctor)null!);
            var exception = await Record.ExceptionAsync(() => _doctorService.ValidateUpdateDocumentDuplicate(documentExpected, id));
            //Assert
            Assert.Null(exception);
        }
        [Fact]
        public async Task ValidateUpdateEmailDuplicate_ShouldThrowDuplicateRegisterException_WhenEmailResulNotIsNullAndIsEqualToEmailExpected()
        {
            //Arrange
            var emailExpected = "emailtest@test.com";
            var id = Guid.NewGuid();
            var doctor = _doctorDataBuilder
                          .WithEmail("emailtest1@test.com")
                          .Build();

            //Act
            _doctorRepositoryMock.GetEmailAsync(emailExpected).Returns(emailExpected);
            _doctorRepositoryMock.GetByIdAsync(id).Returns(doctor);

            //Assert
            await Assert.ThrowsAsync<DuplicateRegisterException>(() =>
             _doctorService.ValidateUpdateEmailDuplicate(emailExpected, id)
            );
        }

        [Fact]
        public async Task ValidateUpdateEmailDuplicate_ShouldNotThrowDuplicateRegisterException_WhenEmailResulIsNull()
        {
            //Arrange
            var emailExpected = "emailtest@test.com";
            var id = Guid.NewGuid();

            //Act
            _doctorRepositoryMock.GetEmailAsync(emailExpected).Returns((string)null!);
            var exception = await Record.ExceptionAsync(() => _doctorService.ValidateUpdateEmailDuplicate(emailExpected, id));

            //Assert
            Assert.Null(exception);
        }

        [Fact]
        public async Task ValidateUpdateEmailDuplicate_ShouldNotThrowDuplicateRegisterException_WhenEmailResulNotIsNullAndIsEqualToEmailExpected()
        {
            //Arrange
            var emailExpected = "emailtest@test.com";
            var id = Guid.NewGuid();
            var doctor = _doctorDataBuilder
                          .WithEmail(emailExpected)
                          .Build();
            //Act
            _doctorRepositoryMock.GetEmailAsync(emailExpected).Returns(emailExpected);
            _doctorRepositoryMock.GetByIdAsync(id).Returns(doctor);
            var exception = await Record.ExceptionAsync(() => _doctorService.ValidateUpdateEmailDuplicate(emailExpected, id));
            //Assert
            Assert.Null(exception);
        }

        [Fact]
        public async Task ValidateUpdateEmailDuplicate_ShouldNotThrowDuplicateRegisterException_WhenEmailResulNotIsNullAndDoctorResultIsNull()
        {
            //Arrange
            var emailExpected = "emailtest@test.com";
            var id = Guid.NewGuid();
           
            //Act
            _doctorRepositoryMock.GetEmailAsync(emailExpected).Returns(emailExpected);
            _doctorRepositoryMock.GetByIdAsync(id).Returns((Doctor)null!);
            var exception = await Record.ExceptionAsync(() => _doctorService.ValidateUpdateEmailDuplicate(emailExpected, id));
            //Assert
            Assert.Null(exception);
        }
    }
}
