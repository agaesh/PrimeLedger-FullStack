
using Moq;
using PrimeAPI.Application.Interface;
using PrimeAPI.Application.Service;
using PrimeAPI.Domain;
using PrimeAPI.Application.DTOs.BillDetails;
using PrimeLedger.Shared.Enums;
using PrimeLedger.Shared.DTO.Products;
using System;
using System.Threading;

namespace PrimeTest.UnitTests
{
    public class BillDetailServiceTests
    {
        [Fact]
        public async Task GetByDocIdAsync_ReturnsPagedItemsAndTotalCount()
        {
            var mocks = CreateMocks();

            mocks.BillDetail
                .Setup(x => x.GetByDocIdAsync(100, 2, 5))
                .ReturnsAsync(new List<BillDetail>
                {
                    new()
                    {
                        Id = 11,
                        DocId = 100,
                        DocumentType = DocumentType.PO,
                        ProductId = 1,
                        ProductUomId = 2,
                        UomId = 3,
                        UomQuantity = 1,
                        Quantity = 1,
                        BaseQuantity = 1
                    }
                });

            mocks.BillDetail
                .Setup(x => x.GetTotalByDocIdAsync(100))
                .ReturnsAsync(12);

            var result = await CreateService(mocks)
                .GetByDocIdAsync(100, 2, 5);

            Assert.Single(result.Items);
            Assert.Equal(11, result.Items[0].Id);
            Assert.Equal(12, result.TotalRecords);
        }

        [Fact]
        public async Task AddAsync_CalculatesConversionDiscountAndTax()
        {
            var mocks = CreateMocks();

            mocks.Product
                .Setup(x => x.GetByIdAsync(
                    1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Product
                {
                    Id = 1,
                    ProductCode = "MOUSE",
                    Description = "Logitech Mouse",
                    UOM = "PCS",
                    IsInventory = true,
                    IsService = false,
                    IsTaxable = true,
                    SellingPrice = 50.00m,
                    CostPrice = 30.00m,
                    IsActive = true
                });

            mocks.ProductMetadata
                .Setup(x => x.GetByIdAsync(2))
                .ReturnsAsync(new ProductMetadata
                {
                    Code = "BOX",
                    Description = "Box",
                    type = Codetype.UOM,
                    Status = StatusEnum.ACTIVE,
                    isDeleted = false
                });

            mocks.ProductUom
                .Setup(x => x.GetByIdAsync(3))
                .ReturnsAsync(new ProductUom
                {
                    Id = 3,
                    ProductId = 1,
                    UomId = 2,
                    ConversionFactor = 10m,
                    IsActive = true
                });

            mocks.Tax
                .Setup(x => x.GetByIdAsync(4))
                .ReturnsAsync(new TaxTreatment
                {
                    Id = 4,
                    Code = "SST",
                    TaxRate = 6m
                });

            mocks.BillDetail
                .Setup(x => x.AddAsync(It.IsAny<BillDetail>()))
                .ReturnsAsync((BillDetail detail) =>
                {
                    detail.Id = 10;
                    return detail;
                });

            mocks.BillHeader
                .Setup(x => x.GetByIdAsync(100))
                .ReturnsAsync(new BillHeader
                {
                    Id = 100,
                    DocumentType = DocumentType.INV,
                    LineAmountTypes = LineAmountTypes.EXCLUSIVE
                });

            mocks.BillHeader
                .Setup(x => x.GetByIdAsync(12))
                .ReturnsAsync(new BillHeader
                {
                    Id = 12,
                    DocumentType = DocumentType.PO
                });

            var service = CreateService(mocks);

            var id = await service.AddAsync(new CreateBillDetailDto
            {
                DocId = 100,
                DocType = "PO",
                DocumentType = DocumentType.INV,
                RefType = DocumentType.PO,
                RefId = 12,
                ProductId = 1,
                ProductUomId = 3,
                UomId = 2,
                TaxId = 4,
                Quantity = 1m,
                Amount = 500m,
                DiscountRate = 10m
            });

            Assert.Equal(10, id);

            mocks.BillDetail.Verify(x =>
                x.AddAsync(It.Is<BillDetail>(detail =>
                    detail.UomQuantity == 10m &&
                    detail.BaseQuantity == 10m &&
                    detail.DocType == "PO" &&
                    detail.RefType == DocumentType.PO &&
                    detail.RefId == 12 &&
                    detail.DiscountAmount == 50m &&
                    detail.Subtotal == 450m &&
                    detail.TaxAmount == 27m &&
                    detail.SubtotalInclTax == 477m)),
                Times.Once);
        }

        [Fact]
        public async Task AddAsync_RejectsProductUomMismatch()
        {
            var mocks = CreateMocks();

            mocks.BillHeader
                .Setup(x => x.GetByIdAsync(100))
                .ReturnsAsync(new BillHeader
                {
                    Id = 100,
                    DocumentType = DocumentType.SO
                });

            mocks.Product
                .Setup(x => x.GetByIdAsync(
                    1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Product
            {
                Id = 1,
                ProductCode = "MOUSE",
                Description = "Logitech Mouse",
                UOM = "PCS",
                IsInventory = true,
                IsService = false,
                IsTaxable = true,
                SellingPrice = 50.00m,
                CostPrice = 30.00m,
                IsActive = true
            });


            mocks.ProductMetadata
                .Setup(x => x.GetByIdAsync(2))
                .ReturnsAsync(new ProductMetadata
                {
                    Code = "BOX",
                    Description = "Box",
                    type = Codetype.UOM,
                    Status = StatusEnum.ACTIVE,
                    isDeleted = false
                });

            mocks.ProductUom
                .Setup(x => x.GetByIdAsync(3))
                .ReturnsAsync(new ProductUom
                {
                    Id = 3,
                    ProductId = 99,
                    UomId = 2,
                    ConversionFactor = 10m,
                    IsActive = true
                });

            var service = CreateService(mocks);

            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.AddAsync(new CreateBillDetailDto
                {
                    DocId = 100,
                    DocumentType = DocumentType.SO,
                    ProductId = 1,
                    ProductUomId = 3,
                    UomId = 2,
                    Quantity = 1m,
                    Amount = 500m
                }));

            Assert.Contains("does not belong", exception.Message);
        }

        [Fact]
        public async Task UpdateAsync_PreservesUomSnapshotWhenConfigurationIsUnchanged()
        {
            var mocks = CreateMocks();

            var existing = new BillDetail
            {
                Id = 10,
                DocId = 100,
                DocumentType = DocumentType.INV,
                ProductId = 1,
                ProductUomId = 3,
                UomId = 2,
                UomQuantity = 10m,
                Quantity = 1m,
                Amount = 500m
            };

            var header = new BillHeader
            {
                Id = 100,
                DocumentType = DocumentType.INV,
                LineAmountTypes = LineAmountTypes.EXCLUSIVE
            };

            header.BillDetails.Add(existing);

            mocks.BillDetail
                .Setup(x => x.GetByIdAsync(10))
                .ReturnsAsync(existing);

            mocks.BillHeader
                .Setup(x => x.GetByIdAsync(100))
                .ReturnsAsync(header);

            mocks.Product
                .Setup(x => x.GetByIdAsync(
                    1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Product
            {
                Id = 1,
                ProductCode = "MOUSE",
                Description = "Logitech Mouse",
                UOM = "PCS",
                IsInventory = true,
                IsService = false,
                IsTaxable = true,
                SellingPrice = 50.00m,
                CostPrice = 30.00m,
                IsActive = true
            });

            mocks.ProductMetadata
                .Setup(x => x.GetByIdAsync(2))
                .ReturnsAsync(new ProductMetadata
                {
                    Code = "BOX",
                    Description = "Box",
                    type = Codetype.UOM,
                    Status = StatusEnum.ACTIVE,
                    isDeleted = false
                });

            mocks.ProductUom
                .Setup(x => x.GetByIdAsync(3))
                .ReturnsAsync(new ProductUom
                {
                    Id = 3,
                    ProductId = 1,
                    UomId = 2,
                    ConversionFactor = 12m,
                    IsActive = true
                });

            var service = CreateService(mocks);

            await service.UpdateAsync(new UpdateBillDetailDto
            {
                Id = 10,
                DocId = 100,
                DocumentType = DocumentType.INV,
                ProductId = 1,
                ProductUomId = 3,
                UomId = 2,
                Quantity = 2m,
                Amount = 500m
            });

            Assert.Equal(10m, existing.UomQuantity);
            Assert.Equal(20m, existing.BaseQuantity);
        }

        private static Mocks CreateMocks() => new()
        {
            BillDetail = new Mock<IBillDetailRepository>(),
            BillHeader = new Mock<IBillHeaderRepository>(),
            Product = new Mock<IProductRepository>(),
            ProductMetadata = new Mock<IProductMetadataRepository>(),
            ProductUom = new Mock<IProductUomRepository>(),
            Tax = new Mock<ITaxTreatmentRepository>(),
            Account = new Mock<IGLAccountRepository>()
        };

        private static BillDetailService CreateService(Mocks mocks) =>
            new(
                mocks.BillDetail.Object,
                mocks.BillHeader.Object,
                mocks.Product.Object,
                mocks.ProductMetadata.Object,
                mocks.ProductUom.Object,
                mocks.Tax.Object,
                mocks.Account.Object
            );

        private sealed class Mocks
        {
            public required Mock<IBillDetailRepository> BillDetail { get; init; }
            public required Mock<IBillHeaderRepository> BillHeader { get; init; }
            public required Mock<IProductRepository> Product { get; init; }
            public required Mock<IProductMetadataRepository> ProductMetadata { get; init; }
            public required Mock<IProductUomRepository> ProductUom { get; init; }
            public required Mock<ITaxTreatmentRepository> Tax { get; init; }
            public required Mock<IGLAccountRepository> Account { get; init; }
        }
    }
}
