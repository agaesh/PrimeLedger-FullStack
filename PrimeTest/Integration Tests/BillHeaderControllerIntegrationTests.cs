using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PrimeAPI.Application.Helpers;
using PrimeAPI.Domain;
using PrimeAPI.Infrasfructure;
using PrimeAPI.Application.DTOs.BillHeaders;
using PrimeLedger.Shared.Enums;

public class BillHeaderControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = CreateJsonOptions();
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public BillHeaderControllerIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateWithMultipleDetails_GetAndUpdate_PreservesAggregateTotals()
    {
        var (contactId, productId, uomId, productUomId) = await SeedBillDependenciesAsync();
        var response = await _client.PostAsJsonAsync("/PrimeApi/bill-headers", new CreateBillHeaderDto
        {
            DocumentNumber = $"PO-{Guid.NewGuid():N}",
            DocumentType = DocumentType.PO,
            DocumentDate = new DateTime(2026, 12, 1),
            ContactId = contactId,
            CurrencyCode = "MYR",
            ExchangeRate = 1.123456m,
            LineAmountTypes = LineAmountTypes.EXCLUSIVE,
            Details =
            [
                new CreateBillHeaderDetailDto
                {
                    ProductId = productId,
                    ProductUomId = productUomId,
                    UomId = uomId,
                    Quantity = 1.2345m,
                    Amount = 2.3456m
                },
                new CreateBillHeaderDetailDto
                {
                    ProductId = productId,
                    ProductUomId = productUomId,
                    UomId = uomId,
                    Quantity = 2m,
                    Amount = 3m
                }
            ]
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<ApiResponse<BillHeaderResponseDto>>(JsonOptions);
        Assert.NotNull(created);
        Assert.True(created.Success);
        Assert.Equal(2, created.Data.Details.Count);
        Assert.Equal(8.8956m, created.Data.TotalAmount);
        var id = created.Data.Id;

        var getResponse = await _client.GetAsync($"/PrimeApi/bill-headers/{id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var retrieved = await getResponse.Content.ReadFromJsonAsync<ApiResponse<BillHeaderResponseDto>>(JsonOptions);
        Assert.NotNull(retrieved);
        Assert.Equal(id, retrieved.Data.Id);
        Assert.All(retrieved.Data.Details, detail =>
        {
            Assert.Equal(id, detail.DocId);
            Assert.Equal(DocumentType.PO, detail.DocumentType);
        });

        var updateResponse = await _client.PutAsJsonAsync($"/PrimeApi/bill-headers/{id}", new UpdateBillHeaderDto
        {
            Id = id,
            DocumentNumber = created.Data.DocumentNumber,
            DocumentDate = new DateTime(2026, 12, 1),
            ContactId = contactId,
            Status = "APPROVED",
            CurrencyCode = "MYR",
            ExchangeRate = 1.123456m,
            LineAmountTypes = LineAmountTypes.EXCLUSIVE
        });

        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);
    }

    [Fact]
    public async Task POHeader_IsAttachedOnlyToPoAndReturnedWithBillHeader()
    {
        var contactId = await SeedCreditorAsync();
        var createBill = await CreateHeaderAsync(contactId, DocumentType.PO);
        Assert.Equal(HttpStatusCode.Created, createBill.StatusCode);
        var billResponse = await createBill.Content.ReadFromJsonAsync<ApiResponse<BillHeaderResponseDto>>(JsonOptions);
        Assert.NotNull(billResponse);
        var billId = billResponse.Data.Id;

        var purchaseOrderResponse = await _client.PostAsJsonAsync(
            "/PrimeApi/po-headers",
            new CreatePOHeaderDto
            {
                BillHeaderId = billId,
                DeliveryAddress = "  Warehouse  ",
                AttentionTo = " Receiving "
            });

        Assert.Equal(HttpStatusCode.Created, purchaseOrderResponse.StatusCode);
        var purchaseOrder = await purchaseOrderResponse.Content
            .ReadFromJsonAsync<ApiResponse<POHeaderResponseDto>>(JsonOptions);
        Assert.NotNull(purchaseOrder);
        Assert.Equal(billId, purchaseOrder.Data.BillHeaderId);
        Assert.Equal("Warehouse", purchaseOrder.Data.DeliveryAddress);

        var getResponse = await _client.GetAsync($"/PrimeApi/bill-headers/{billId}");
        var retrieved = await getResponse.Content.ReadFromJsonAsync<ApiResponse<BillHeaderResponseDto>>(JsonOptions);
        Assert.NotNull(retrieved);
        Assert.Equal(billId, retrieved.Data.POHeader!.BillHeaderId);

        var invoiceResponse = await CreateHeaderAsync(contactId, DocumentType.INV);
        var invoice = await invoiceResponse.Content.ReadFromJsonAsync<ApiResponse<BillHeaderResponseDto>>(JsonOptions);
        Assert.NotNull(invoice);
        var invalidPurchaseOrder = await _client.PostAsJsonAsync(
            "/PrimeApi/po-headers",
            new CreatePOHeaderDto { BillHeaderId = invoice.Data.Id });
        Assert.Equal(HttpStatusCode.BadRequest, invalidPurchaseOrder.StatusCode);
    }

    private async Task<HttpResponseMessage> CreateHeaderAsync(int contactId, DocumentType documentType) =>
        await _client.PostAsJsonAsync("/PrimeApi/bill-headers", new CreateBillHeaderDto
        {
            DocumentNumber = $"{documentType}-{Guid.NewGuid():N}",
            DocumentType = documentType,
            DocumentDate = new DateTime(2026, 12, 1),
            ContactId = contactId,
            CurrencyCode = "MYR",
            ExchangeRate = 1m,
            LineAmountTypes = LineAmountTypes.EXCLUSIVE
        });

    private async Task<int> SeedCreditorAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var accountId = await db.GlAccounts.Select(account => account.Id).FirstAsync();
        var creditor = new Creditor
        {
            CreditorCode = $"BILL-{Guid.NewGuid():N}",
            CreditorName = "Bill Header Test Creditor",
            CreditorType = CreditorType.TradeCreditor,
            RelationshipType = RelationshipType.External,
            APControlAccountId = accountId,
            IsActive = true
        };
        db.Creditors.Add(creditor);
        await db.SaveChangesAsync();
        return creditor.Id;
    }

    private async Task<(int ContactId, int ProductId, int UomId, int ProductUomId)> SeedBillDependenciesAsync()
    {
        var contactId = await SeedCreditorAsync();
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var baseUom = new ProductMetadata
        {
            Code = "EA",
            Description = "Each",
            type = Codetype.UOM,
            Status = StatusEnum.ACTIVE,
            isDeleted = false,
            CreatedAt = DateTime.UtcNow
        };
        var uom = new ProductMetadata
        {
            Code = "BOX",
            Description = "Box",
            type = Codetype.UOM,
            Status = StatusEnum.ACTIVE,
            isDeleted = false,
            CreatedAt = DateTime.UtcNow
        };
        var product = new Product
        {
            ProductCode = $"BILL-{Guid.NewGuid():N}",
            Description = "Bill Header Test Product",
            UOM = baseUom.Code,
            IsInventory = true,
            IsActive = true
        };
        db.Products.Add(product);
        db.ProductMetadata.AddRange(baseUom, uom);
        await db.SaveChangesAsync();

        var productUom = new ProductUom
        {
            ProductId = product.Id,
            UomId = uom.Id,
            BaseUomId = baseUom.Id,
            ConversionFactor = 12m,
            IsActive = true
        };
        db.ProductUoms.Add(productUom);
        await db.SaveChangesAsync();
        return (contactId, product.Id, uom.Id, productUom.Id);
    }

    private static JsonSerializerOptions CreateJsonOptions()
    {
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        options.Converters.Add(new JsonStringEnumConverter());
        return options;
    }
}
