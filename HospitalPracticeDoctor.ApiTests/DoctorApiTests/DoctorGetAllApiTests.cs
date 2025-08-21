using HospitalPracticeDoctor.Application.UseCases.Doctors.GetAll;
using System.Net;
using System.Net.Http.Json;

namespace HospitalPracticeDoctor.ApiTests.DoctorApiTests
{
    public class DoctorGetAllApiTests : IClassFixture<ApiApp<Program>>
    {
        private readonly HttpClient _client;
        private readonly SpecialismSeedDatabaseMemory _specialismSeedDatabaseMemory;
        private readonly DoctorSeedDatabaseMemory _doctorSeedDatabaseMemory;

        public DoctorGetAllApiTests(ApiApp<Program> apiApp)
        {
            _specialismSeedDatabaseMemory = new SpecialismSeedDatabaseMemory();
            _doctorSeedDatabaseMemory = new DoctorSeedDatabaseMemory();
            _client = apiApp.CreateClient();
        }

        [Fact]
        public async Task GetAllDoctorApi_ShouldReturnStatus200_ReturnsDataCountThanorEqual2()
        {
            //Arrange
            var specialismId1 = await _specialismSeedDatabaseMemory.SeedSpecialismDatabase("Pediatría");
            var specialismId2 = await _specialismSeedDatabaseMemory.SeedSpecialismDatabase("Dermatología");
            await _doctorSeedDatabaseMemory.SeedDoctorDatabase("doctor1@test.com","1565856",specialismId1);
            await _doctorSeedDatabaseMemory.SeedDoctorDatabase("doctor2@test.com","9669656",specialismId2);

            //Act

            var response = await _client.GetAsync($"{ApiApp<Program>.PathApiDoctor}/get-all");
            var content = await response.Content.ReadFromJsonAsync<GetAllResponse>();
            //Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.True(content!.Doctors.Count >= 2);
        }

    }
}
