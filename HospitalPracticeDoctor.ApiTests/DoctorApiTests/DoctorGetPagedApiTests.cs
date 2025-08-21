using HospitalPracticeDoctor.Application.UseCases.Doctors.GetAll;
using HospitalPracticeDoctor.Application.UseCases.Doctors.GetPaged;
using System.Net;
using System.Net.Http.Json;

namespace HospitalPracticeDoctor.ApiTests.DoctorApiTests
{
    public class DoctorGetPagedApiTests: IClassFixture<ApiApp<Program>>
    {
        private readonly HttpClient _client;
        private readonly SpecialismSeedDatabaseMemory _specialismSeedDatabaseMemory;
        private readonly DoctorSeedDatabaseMemory _doctorSeedDatabaseMemory;

        public DoctorGetPagedApiTests(ApiApp<Program> apiApp)
        {
            _specialismSeedDatabaseMemory = new SpecialismSeedDatabaseMemory();
            _doctorSeedDatabaseMemory = new DoctorSeedDatabaseMemory();
            _client = apiApp.CreateClient();
        }

        [Fact]
        public async Task GetPagedDoctorApi_ShouldReturnStatus200_ShouldReturnPagedResult()
        {
            //Arrange
            int pageSize = 3;

            var specialismId1 = await _specialismSeedDatabaseMemory.SeedSpecialismDatabase("Pediatría");
            var specialismId2 = await _specialismSeedDatabaseMemory.SeedSpecialismDatabase("Dermatología");
            await _doctorSeedDatabaseMemory.SeedDoctorDatabase("doctor3@test.com", "15467536", specialismId1);
            await _doctorSeedDatabaseMemory.SeedDoctorDatabase("doctor4@test.com", "98794654", specialismId2);
            await _doctorSeedDatabaseMemory.SeedDoctorDatabase("doctor5@test.com", "35357", specialismId1);
            await _doctorSeedDatabaseMemory.SeedDoctorDatabase("doctor6@test.com", "9625656", specialismId2);

            //Act
            var response = await _client.GetAsync($"{ApiApp<Program>.PathApiDoctor}/get-paged?PageNumber=1&PageSize={pageSize}");
            var content = await response.Content.ReadFromJsonAsync<GetPagedResponse>();

            //Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.True(content!.Items.Count == pageSize);
            Assert.True(content.PageSize == pageSize);
        }
    }
}
