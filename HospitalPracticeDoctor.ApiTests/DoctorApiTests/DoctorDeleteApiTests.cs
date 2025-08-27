using System.Net;
using System.Net.Http.Json;

namespace HospitalPracticeDoctor.ApiTests.DoctorApiTests
{
    public class DoctorDeleteApiTests: IClassFixture<ApiApp<Program>>
    {
        private readonly HttpClient _client;
        private readonly SpecialismSeedDatabaseMemory _specialismSeedDatabaseMemory;
        private readonly DoctorSeedDatabaseMemory _doctorSeedDatabaseMemory;

        public DoctorDeleteApiTests(ApiApp<Program> apiApp)
        {
            _client = apiApp.CreateClient();
            _specialismSeedDatabaseMemory = new SpecialismSeedDatabaseMemory();
            _doctorSeedDatabaseMemory = new DoctorSeedDatabaseMemory();
            var token = ApiApp<Program>.GenerateJwtToken();
            ApiApp<Program>.GenerateAutorization(_client, token);
        }

        [Fact]
        public async Task DeleteDoctor_ShouldReturnsStatus200_WhenDoctorIsFound()
        {
            //Arrange
            var specialismId = await _specialismSeedDatabaseMemory
                                     .SeedSpecialismDatabase("Pediatría");

            var doctor = await _doctorSeedDatabaseMemory
                               .SeedDoctorDatabase("doctor1delete@test.com",
                               "646576576",
                               specialismId);

            //Act

            var response = await _client.DeleteAsync($"{ApiApp<Program>.PathApiDoctor}/delete/{doctor.Id}");
            var responseById = await _client.GetAsync($"{ApiApp<Program>.PathApiDoctor}/get-by-id?Id={doctor.Id}");

            //Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, responseById.StatusCode);
        }

        [Fact]
        public async Task DeleteDoctor_ShouldReturnsStatus404_WhenDoctorIsNotFound()
        {
            //Arrange
            var id = Guid.NewGuid();

            //Act
            var response = await _client.DeleteAsync($"{ApiApp<Program>.PathApiDoctor}/delete/{id}");
           
            //Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
