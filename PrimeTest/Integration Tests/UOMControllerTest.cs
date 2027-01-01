using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using PrimeAPI.Application.Helpers;
using PrimeAPI.Domain;
using PrimeLedger.Shared.DTO.Products;
using PrimeLedger.Shared.Enums;

namespace PrimeTest.Integration_Tests
{
    public class UOMControllerTest : IClassFixture<CustomWebApplicationFactory>
    {
        private const string UomsUrl = "/PrimeAPI/UOM";
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        private readonly HttpClient _client;

        public UOMControllerTest(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task CreateGetUpdateAndDeleteUom_WorksThroughApi()
        {
            var code = $"TEST-UOM-{Guid.NewGuid():N}";
            var createResponse = await _client.PostAsJsonAsync(UomsUrl, CreateUom(code));

            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
            var created = await createResponse.Content.ReadFromJsonAsync<ProductMetadataDTO>(JsonOptions);
            Assert.NotNull(created);
            Assert.Equal(code, created.Code);
            Assert.Equal(Codetype.UOM, created.Type);

            var getResponse = await _client.GetAsync($"{UomsUrl}/{created.Id}");
            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
            var fetched = await getResponse.Content.ReadFromJsonAsync<ProductMetadata>(JsonOptions);
            Assert.NotNull(fetched);
            Assert.Equal(code, fetched.Code);
            Assert.Equal(Codetype.UOM, fetched.type);

            var update = new UpdateProductMetadataDTO
            {
                Description = "Updated test UOM",
                Status = StatusEnum.INACTIVE
            };
            var updateResponse = await _client.PutAsJsonAsync($"{UomsUrl}/{created.Id}", update);
            Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

            var updatedResponse = await _client.GetAsync($"{UomsUrl}/{created.Id}");
            Assert.Equal(HttpStatusCode.OK, updatedResponse.StatusCode);
            var updated = await updatedResponse.Content.ReadFromJsonAsync<ProductMetadata>(JsonOptions);
            Assert.NotNull(updated);
            Assert.Equal(update.Description, updated.Description);
            Assert.Equal(StatusEnum.INACTIVE, updated.Status);

            var deleteResponse = await _client.DeleteAsync($"{UomsUrl}/{created.Id}");
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

            var deletedGetResponse = await _client.GetAsync($"{UomsUrl}/{created.Id}");
            Assert.Equal(HttpStatusCode.NotFound, deletedGetResponse.StatusCode);
        }

        [Fact]
        public async Task GetUoms_ReturnsPagedProductMetadataAndRejectsInvalidPage()
        {
            var firstCode = $"TEST-UOM-{Guid.NewGuid():N}";
            var secondCode = $"TEST-UOM-{Guid.NewGuid():N}";
            Assert.Equal(HttpStatusCode.Created, (await _client.PostAsJsonAsync(UomsUrl, CreateUom(firstCode))).StatusCode);
            Assert.Equal(HttpStatusCode.Created, (await _client.PostAsJsonAsync(UomsUrl, CreateUom(secondCode))).StatusCode);

            var firstPageResponse = await _client.GetAsync($"{UomsUrl}?pageNumber=1&pageSize=1");
            Assert.Equal(HttpStatusCode.OK, firstPageResponse.StatusCode);
            var firstPage = await firstPageResponse.Content.ReadFromJsonAsync<PagedResult<ProductMetadata>>(JsonOptions);
            Assert.NotNull(firstPage);
            Assert.Equal(1, firstPage.PageNumber);
            Assert.Equal(1, firstPage.PageSize);
            Assert.Single(firstPage.Items);
            Assert.True(firstPage.TotalRecords >= 2);
            Assert.True(firstPage.TotalPages >= 2);

            var returnedCodes = new HashSet<string>(firstPage.Items.Select(item => item.Code));
            for (var pageNumber = 2; pageNumber <= firstPage.TotalPages; pageNumber++)
            {
                var response = await _client.GetAsync($"{UomsUrl}?pageNumber={pageNumber}&pageSize=1");
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                var page = await response.Content.ReadFromJsonAsync<PagedResult<ProductMetadata>>(JsonOptions);
                Assert.NotNull(page);
                returnedCodes.UnionWith(page.Items.Select(item => item.Code));
            }

            Assert.Contains(firstCode, returnedCodes);
            Assert.Contains(secondCode, returnedCodes);

            var invalidPageResponse = await _client.GetAsync($"{UomsUrl}?pageNumber=0&pageSize=1");
            Assert.Equal(HttpStatusCode.BadRequest, invalidPageResponse.StatusCode);
        }

        private static CreateProductMetadataDTO CreateUom(string code) =>
            new()
            {
                Code = code,
                Description = "Test UOM",
                Type = Codetype.UOM,
                Status = StatusEnum.ACTIVE,
                ParentId = null
            };
    }
}
