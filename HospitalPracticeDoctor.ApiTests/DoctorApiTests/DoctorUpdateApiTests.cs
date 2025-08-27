using System.Net;
using System.Net.Http.Json;

namespace HospitalPracticeDoctor.ApiTests.DoctorApiTests
{
    public class DoctorUpdateApiTests : IClassFixture<ApiApp<Program>>
    {
        private readonly HttpClient _client;
        private readonly DoctorDataBuilderApi _doctorDataBuilderApi;
        private readonly SpecialismSeedDatabaseMemory _specialismSeedDatabaseMemory;
        private readonly DoctorSeedDatabaseMemory _doctorSeedDatabaseMemory;

        public DoctorUpdateApiTests(ApiApp<Program> apiApp)
        {
            _doctorDataBuilderApi = new DoctorDataBuilderApi();
            _specialismSeedDatabaseMemory = new SpecialismSeedDatabaseMemory();
            _doctorSeedDatabaseMemory = new DoctorSeedDatabaseMemory();
            _client = apiApp.CreateClient();

            var token = ApiApp<Program>.GenerateJwtToken();
            ApiApp<Program>.GenerateAutorization(_client, token);
        }

        [Fact]
        public async Task UpdateDoctorApi_ShouldReturnStatus200_WhenDoctorIsValid()
        {
            //Arrange
            var specialismId = await _specialismSeedDatabaseMemory
                                     .SeedSpecialismDatabase("Cardiology");

            var doctor = await _doctorSeedDatabaseMemory
                               .SeedDoctorDatabase("doctor1update@test.com",
                               "65745752",
                               specialismId);

            var commandUpdate = _doctorDataBuilderApi
                           .WithSpecialismId(specialismId)
                           .WithFirstName("name test")
                           .WithDocument(doctor.Document.Value)
                           .WithEmail(doctor.Email.Value)
                           .UpdateCommand(doctor.Id);
            
            //Act
            var response = await _client.PutAsJsonAsync($"{ApiApp<Program>.PathApiDoctor}/update/{doctor.Id}", commandUpdate);
            var id = await response.Content.ReadFromJsonAsync<Guid>();
            //Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(doctor.Id, id);
        }
    }
}
