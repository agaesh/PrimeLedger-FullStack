using Microsoft.EntityFrameworkCore;
using PrimeAPI.Application.Service;
using PrimeAPI.Domain;
using PrimeAPI.Infrasfructure;
using PrimeAPI.Repositories;
using PrimeLedger.Shared.Enums;

namespace PrimeTest.UnitTests
{
    public class ProductMetadataServiceTests
    {
        [Fact]
        public async Task GetByTypeReturnsRequestedPageAndTotalPageCount()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new AppDbContext(options);
            context.ProductMetadata.AddRange(
                CreateMetadata("BR-001", Codetype.BRAND),
                CreateMetadata("BR-002", Codetype.BRAND),
                CreateMetadata("BR-003", Codetype.BRAND));
            await context.SaveChangesAsync();

            var service = new ProductMetadataService(new ProductMetadataRepository(context));

            var result = await service.GetByType(Codetype.BRAND, pageNumber: 2, pageSize: 2);

            Assert.Equal(3, result.TotalRecords);
            Assert.Equal(2, result.TotalPages);
            Assert.Equal(2, result.PageNumber);
            Assert.Equal(2, result.PageSize);
            Assert.Equal("BR-003", Assert.Single(result.Items).Code);
        }

        [Fact]
        public async Task GetSubByParentCodePagesOnlyMatchingMetadata()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new AppDbContext(options);
            var parent = CreateMetadata("GR-001", Codetype.GROUP);
            var otherParent = CreateMetadata("GR-002", Codetype.GROUP);
            context.ProductMetadata.AddRange(parent, otherParent);
            await context.SaveChangesAsync();

            context.ProductMetadata.AddRange(
                CreateMetadata("SG-001", Codetype.SUBGROUP, parent.Id),
                CreateMetadata("SG-002", Codetype.SUBGROUP, parent.Id),
                CreateMetadata("SG-003", Codetype.SUBGROUP, otherParent.Id));
            await context.SaveChangesAsync();

            var service = new ProductMetadataService(new ProductMetadataRepository(context));

            var result = await service.GetSubByParentCode(
                Codetype.SUBGROUP,
                parent.Id,
                pageNumber: 2,
                pageSize: 1);

            Assert.Equal(2, result.TotalRecords);
            Assert.Equal(2, result.TotalPages);
            Assert.Equal("SG-002", Assert.Single(result.Items).Code);
        }

        private static ProductMetadata CreateMetadata(string code, Codetype type, int? parentId = null) =>
            new()
            {
                Code = code,
                Description = code,
                type = type,
                Status = StatusEnum.ACTIVE,
                ParentId = parentId,
                CreatedAt = DateTime.UtcNow
            };
    }
}
