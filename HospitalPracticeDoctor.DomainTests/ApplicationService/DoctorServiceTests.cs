using HospitalPracticeDoctor.Application.Services;
using HospitalPracticeDoctor.Domain.Exceptions;
using HospitalPracticeDoctor.Domain.Ports;
using NSubstitute;

namespace HospitalPracticeDoctor.DomainTests.ApplicationService
{
    public class DoctorServiceTests
    {
        private readonly DoctorService _doctorService;
        private readonly IDoctorRepository _doctorRepositoryMock;

        public DoctorServiceTests()
        {
            _doctorRepositoryMock = Substitute.For<IDoctorRepository>();
            _doctorService = new DoctorService(_doctorRepositoryMock);
        }

        [Fact]
        public async Task ValidateDocumentDuplicate_ShouldThrowDuplicateRegisterException_WhenDocumentResulNotIsNull()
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
        public async Task ValidateDocumentDuplicate_ShouldNotThrowDuplicateRegisterException_WhenDocumentResulIsNull()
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
        public async Task ValidateEmailDuplicate_ShouldThrowDuplicateRegisterException_WhenEmailResulNotIsNull()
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
        public async Task ValidateEmailDuplicate_ShouldNotThrowDuplicateRegisterException_WhenEmailResulIsNull()
        {
            //Arrange
            var email = "emailtest@test.com";

            //Act
            _doctorRepositoryMock.GetEmailAsync(email).Returns((string)null!);
            var exception = await Record.ExceptionAsync(() => _doctorService.ValidateRegisterEmailDuplicate(email));

            //Assert
            Assert.Null(exception);
        }
    }
}
