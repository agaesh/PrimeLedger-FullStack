using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using PrimeAPI.Application.DTOs.BillDetails;
using PrimeAPI.Application.Helpers;

public class BillDetailControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public BillDetailControllerIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetByDocId_ReturnsPagedBillDetailsInApiResponse()
    {
        var response = await _client.GetAsync(
            "/PrimeApi/bill-details/document/123?pageNumber=2&pageSize=5");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<ApiResponse<PagedResult<BillDetailDto>>>(
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.Equal("Bill details retrieved successfully.", result.Message);
        Assert.Empty(result.Data.Items);
        Assert.Equal(0, result.Data.TotalRecords);
        Assert.Equal(2, result.Data.PageNumber);
        Assert.Equal(5, result.Data.PageSize);
        Assert.Equal(0, result.Data.TotalPages);
    }
}
