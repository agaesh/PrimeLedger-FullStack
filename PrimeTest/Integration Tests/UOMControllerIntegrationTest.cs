
using Xunit;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using PrimeAPI.IntegrationTests;
using PrimeLedger.Shared.DTO.Products;
using PrimeLedger.Shared.Enums;

namespace PrimeAPI.IntegrationTests.Controllers
{
    public class UOMControllerIntegrationTests
        : IClassFixture<CustomWebApplicationFactory>,
          IAsyncLifetime
    {
        private readonly HttpClient _client;

        public UOMControllerIntegrationTests(
            CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        public Task InitializeAsync()
        {
            // The test database must already be migrated.
            return Task.CompletedTask;
        }

        public Task DisposeAsync()
        {
            return Task.CompletedTask;
        }

        // ==========================================
        // GET ALL UOMS
        // ==========================================

        [Fact]
        public async Task GetUOMs_ReturnsOk()
        {
            // Act
            var response = await _client.GetAsync("/api/UOM");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();

            Assert.False(string.IsNullOrWhiteSpace(content));
        }

        // ==========================================
        // GET UOM BY ID
        // ==========================================

        [Fact]
        public async Task GetUOM_ReturnsNotFound_WhenIdDoesNotExist()
        {
            // Arrange
            int id = int.MaxValue;

            // Act
            var response = await _client.GetAsync($"/api/UOM/{id}");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task GetUOM_ReturnsOk_WhenUOMExists()
        {
            // Arrange
            var createdId = await CreateTestUOM();

            // Act
            var response = await _client.GetAsync(
                $"/api/UOM/{createdId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        // ==========================================
        // CREATE UOM
        // ==========================================

        [Fact]
        public async Task CreateUOM_ReturnsCreated_WhenValid()
        {
            // Arrange
            var dto = CreateValidUOMDTO();

            // Act
            var response = await _client.PostAsJsonAsync(
                "/api/UOM", dto);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            Assert.NotNull(response.Headers.Location);
        }

        [Fact]
        public async Task CreateUOM_ReturnsBadRequest_WhenTypeIsInvalid()
        {
            // Arrange
            var dto = CreateValidUOMDTO();
            dto.Type = (Codetype)999;

            // Act
            var response = await _client.PostAsJsonAsync(
                "/api/UOM", dto);

            // Assert
            Assert.Equal(
                HttpStatusCode.BadRequest,
                response.StatusCode);
        }

        // ==========================================
        // UPDATE UOM
        // ==========================================

        [Fact]
        public async Task UpdateUOM_ReturnsOk_WhenUOMExists()
        {
            // Arrange
            var id = await CreateTestUOM();

            var dto = CreateValidUpdateDTO();

            // Act
            var response = await _client.PutAsJsonAsync(
                $"/api/UOM/{id}", dto);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task UpdateUOM_ReturnsNotFound_WhenUOMDoesNotExist()
        {
            // Arrange
            var dto = CreateValidUpdateDTO();

            // Act
            var response = await _client.PutAsJsonAsync(
                $"/api/UOM/{int.MaxValue}", dto);

            // Assert
            Assert.Equal(
                HttpStatusCode.NotFound,
                response.StatusCode);
        }

        // ==========================================
        // DELETE UOM
        // ==========================================

        [Fact]
        public async Task DeleteUOM_ReturnsNoContent_WhenUOMExists()
        {
            // Arrange
            var id = await CreateTestUOM();

            // Act
            var response = await _client.DeleteAsync(
                $"/api/UOM/{id}");

            // Assert
            Assert.Equal(
                HttpStatusCode.NoContent,
                response.StatusCode);

            // Verify deletion through the actual GET endpoint.
            var getResponse = await _client.GetAsync(
                $"/api/UOM/{id}");

            Assert.Equal(
                HttpStatusCode.NotFound,
                getResponse.StatusCode);
        }

        // ==========================================
        // TEST DATA HELPERS
        // ==========================================

        private async Task<int> CreateTestUOM()
        {
            var dto = CreateValidUOMDTO();

            var response = await _client.PostAsJsonAsync(
                "/api/UOM", dto);

            response.EnsureSuccessStatusCode();

            // CreatedAtAction should return the generated ID
            // in the Location header.
            var location = response.Headers.Location;

            Assert.NotNull(location);

            var getResponse = await _client.GetAsync(location);
            getResponse.EnsureSuccessStatusCode();

            var json = await getResponse.Content.ReadAsStringAsync();

            using var document = JsonDocument.Parse(json);

            // Adjust this path if your ApiResponse wrapper
            // serializes its data differently.
            return document.RootElement
                .GetProperty("data")
                .GetProperty("id")
                .GetInt32();
        }

        private CreateProductMetadataDTO CreateValidUOMDTO()
        {
            return new CreateProductMetadataDTO
            {
                Code = "BOX",
                Description = "BOX uom",
                Type = Codetype.UOM

                // Add your actual required DTO properties here.
                // Example: Code, Description.
            };
        }

        private UpdateProductMetadataDTO CreateValidUpdateDTO()
        {
            return new UpdateProductMetadataDTO
            {
                // Add your actual required update properties here.
                // Example: Description.
            };
        }
    }
}
