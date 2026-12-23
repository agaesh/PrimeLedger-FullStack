using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using PrimeAPI.Application.DTOs.Creditor;
using PrimeAPI.Application.DTOs.Debtor;
using PrimeLedger.Shared.Enums;
using Xunit;

public class DebtorCreditorControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public DebtorCreditorControllerIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Debtor_CreateSearchUpdateAndSoftDelete_Work()
    {
        var create = new DebtorCreateDTO
        {
            DebtorCode = "D-100",
            DebtorName = "Acme Customer",
            DebtorType = DebtorType.TradeDebtor,
            RelationshipType = RelationshipType.External,
            CurrencyCode = "MYR",
            CreditLimit = 5000m,
            CreditTermDays = 30,
            ARControlAccountId = 1
        };

        var post = await _client.PostAsJsonAsync("/PrimeApi/debtors", create);
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
        var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        jsonOptions.Converters.Add(new JsonStringEnumConverter());
        var created = await post.Content.ReadFromJsonAsync<DebtorDTO>(jsonOptions);
        Assert.NotNull(created);

        var get = await _client.GetAsync("/PrimeApi/debtors/by-code/D-100");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);

        var update = new DebtorUpdateDTO
        {
            Id = created.Id,
            DebtorCode = "D-100",
            DebtorName = "Acme Customer Updated",
            DebtorType = DebtorType.TradeDebtor,
            RelationshipType = RelationshipType.External,
            CurrencyCode = "MYR",
            CreditLimit = 6000m,
            CreditTermDays = 30,
            ARControlAccountId = 1
        };
        Assert.Equal(HttpStatusCode.NoContent,
            (await _client.PutAsJsonAsync($"/PrimeApi/debtors/{created.Id}", update)).StatusCode);

        Assert.Equal(HttpStatusCode.NoContent,
            (await _client.DeleteAsync($"/PrimeApi/debtors/{created.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await _client.GetAsync($"/PrimeApi/debtors/{created.Id}")).StatusCode);
    }

    [Fact]
    public async Task Creditor_CreateAndRejectWrongGLAccountType_Work()
    {
        var create = new CreditorCreateDTO
        {
            CreditorCode = "C-100",
            CreditorName = "Acme Supplier",
            CreditorType = CreditorType.TradeCreditor,
            RelationshipType = RelationshipType.External,
            CurrencyCode = "MYR",
            PaymentTermDays = 30,
            APControlAccountId = 2
        };
        Assert.Equal(HttpStatusCode.Created,
            (await _client.PostAsJsonAsync("/PrimeApi/creditors", create)).StatusCode);

        var wrongAccount = new CreditorCreateDTO
        {
            CreditorCode = "C-101",
            CreditorName = "Wrong Account Supplier",
            CreditorType = CreditorType.TradeCreditor,
            RelationshipType = RelationshipType.External,
            CurrencyCode = "MYR",
            APControlAccountId = 1
        };
        Assert.Equal(HttpStatusCode.BadRequest,
            (await _client.PostAsJsonAsync("/PrimeApi/creditors", wrongAccount)).StatusCode);
    }

    [Fact]
    public async Task Debtor_NegativeCreditLimit_IsRejected()
    {
        var create = new DebtorCreateDTO
        {
            DebtorCode = "D-NEG",
            DebtorName = "Negative Limit",
            DebtorType = DebtorType.TradeDebtor,
            RelationshipType = RelationshipType.External,
            CurrencyCode = "MYR",
            CreditLimit = -1m,
            ARControlAccountId = 1
        };

        Assert.Equal(HttpStatusCode.BadRequest,
            (await _client.PostAsJsonAsync("/PrimeApi/debtors", create)).StatusCode);
    }

    [Fact]
    public async Task DuplicateCodes_AreRejected()
    {
        var debtor = new DebtorCreateDTO
        {
            DebtorCode = "D-DUP",
            DebtorName = "First Debtor",
            DebtorType = DebtorType.TradeDebtor,
            RelationshipType = RelationshipType.External,
            CurrencyCode = "MYR",
            ARControlAccountId = 1
        };
        Assert.Equal(HttpStatusCode.Created,
            (await _client.PostAsJsonAsync("/PrimeApi/debtors", debtor)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,
            (await _client.PostAsJsonAsync("/PrimeApi/debtors", debtor)).StatusCode);
    }
}
