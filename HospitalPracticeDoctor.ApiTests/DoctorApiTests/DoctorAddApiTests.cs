using System.Net;
using System.Net.Http.Json;

namespace HospitalPracticeDoctor.ApiTests.DoctorApiTests
{
    public class DoctorAddApiTests: IClassFixture<ApiApp<Program>>
    {
        private readonly HttpClient _client;
        private readonly DoctorDataBuilderApi _doctorDataBuilderApi;
        private readonly SpecialismSeedDatabaseMemory _specialismSeedDatabaseMemory;

        public DoctorAddApiTests(ApiApp<Program> apiApp)
        {
            _doctorDataBuilderApi = new DoctorDataBuilderApi();
            _specialismSeedDatabaseMemory = new SpecialismSeedDatabaseMemory();
            _client = apiApp.CreateClient();

            var token = ApiApp<Program>.GenerateJwtToken();
            ApiApp<Program>.GenerateAutorization(_client, token);
        }

        [Fact]
        public async Task CreateDoctorApi_ShouldReturnStatus201_WhenDoctorIsValid()
        {

            //Arrange
            var id = await _specialismSeedDatabaseMemory.SeedSpecialismDatabase("Cardiology");

            var command = _doctorDataBuilderApi
                           .WithSpecialismId(id)
                           .AddDoctorCommand();

            //Act
            var response = await _client.PostAsJsonAsync($"{ApiApp<Program>.PathApiDoctor}/add",command);

            //Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task CreateDoctorApi_ShouldReturnStatus400_WhenBirthDateIsInavalid()
        {
            //Arrange
            DateOnly today = DateOnly.FromDateTime(DateTime.Now);

            var command = _doctorDataBuilderApi
                           .WithBirthDate(today.AddDays(1))
                           .AddDoctorCommand();
            //Act
            var response = await _client.PostAsJsonAsync($"{ApiApp<Program>.PathApiDoctor}/add", command);
            //Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
