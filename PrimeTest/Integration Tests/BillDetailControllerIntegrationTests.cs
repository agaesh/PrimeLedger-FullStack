using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using PrimeLedger.Shared.DTO.BillDetails;
using PrimeAPI.Application.Helpers;

public class BillDetailControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public BillDetailControllerIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetByDocId_ReturnsPagedBillDetails()
    {
        var response = await _client.GetAsync(
            "/PrimeApi/bill-details/document/123?pageNumber=2&pageSize=5");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<PagedResult<BillDetailDto>>(
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        Assert.NotNull(result);
        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalRecords);
        Assert.Equal(2, result.PageNumber);
        Assert.Equal(5, result.PageSize);
        Assert.Equal(0, result.TotalPages);
    }
}
