using HospitalPracticeDoctor.Application.UseCases.Doctors.GetById;
using HospitalPracticeDoctor.Application.UseCases.Doctors.GetPaged;
using System.Net.Http.Json;

namespace HospitalPracticeDoctor.ApiTests.DoctorApiTests
{
    public class DoctorGetByIdApiTests : IClassFixture<ApiApp<Program>>
    {
        private readonly HttpClient _client;
        private readonly SpecialismSeedDatabaseMemory _specialismSeedDatabaseMemory;
        private readonly DoctorSeedDatabaseMemory _doctorSeedDatabaseMemory;

        public DoctorGetByIdApiTests(ApiApp<Program> apiApp)
        {
            _specialismSeedDatabaseMemory = new SpecialismSeedDatabaseMemory();
            _doctorSeedDatabaseMemory = new DoctorSeedDatabaseMemory();
            _client = apiApp.CreateClient();
        }

        [Fact]
        public async Task GetDoctorById_ShouldReturnStatus200AndEqualObject_WhenDoctorIsFound()
        {
            //Arrange
            var specialismId = await _specialismSeedDatabaseMemory.SeedSpecialismDatabase("Neurología");
            var doctor = await _doctorSeedDatabaseMemory.SeedDoctorDatabase("doctor7@test.com", "65465725", specialismId);

            //Act
            var response = await _client.GetAsync($"{ApiApp<Program>.PathApiDoctor}/get-by-id?Id={doctor.Id}");
            var content = await response.Content.ReadFromJsonAsync<GetByIdResponse>();
            //Assert
            Assert.Equal(doctor.Id,content!.Doctor.Id);
            Assert.Equal(doctor.Name.Value,content!.Doctor.Name);
            Assert.Equal(doctor.LastName.Value,content!.Doctor.LastName);
            Assert.Equal(doctor.Email.Value,content!.Doctor.Email);
            Assert.Equal(doctor.PhoneNumber.Value,content!.Doctor.PhoneNumber);
            Assert.Equal(doctor.Address.Value,content!.Doctor.Address);
            Assert.Equal(doctor.Document.Value,content!.Doctor.Document);
            Assert.Equal(doctor.DocumentType.Value,content!.Doctor.DocumentType);
            Assert.Equal(doctor.Age.Value,content!.Doctor.Age);
            Assert.Equal(doctor.Birthdate.Value,content!.Doctor.BirthDate);
            Assert.Equal(doctor.MedicalRecordNumber.Value,content!.Doctor.MedicalRecordNumber);
            Assert.Equal(doctor.SpecialismId,content!.Doctor.Specialism.Id);
        }

        [Fact]
        public async Task GetDoctorById_ShouldReturnStatus404_WhenDoctorIsNotFound()
        {
            //Arrange
            var id = Guid.NewGuid();
            //Act
            var response = await _client.GetAsync($"{ApiApp<Program>.PathApiDoctor}/get-by-id?Id={id}");
            //Assert
            Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
