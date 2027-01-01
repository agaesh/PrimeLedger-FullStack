using Microsoft.EntityFrameworkCore;
using PrimeAPI.Application.Models;
using PrimeAPI.Infrasfructure;
using PrimeAPI.Infrastructure.Repositories;
using PrimeAPI.Domain;

namespace PrimeTest.UnitTests
{
    public class ProductRepositoryTests
    {
        [Fact]
        public void ProductGlAccountIdsReferenceGlAccounts()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new AppDbContext(options);
            var productEntity = context.Model.FindEntityType(typeof(Product));

            Assert.NotNull(productEntity);
            var foreignKeyProperties = productEntity!.GetForeignKeys()
                .Where(foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(GlAccount))
                .SelectMany(foreignKey => foreignKey.Properties)
                .Select(property => property.Name)
                .ToHashSet();

            Assert.Equal(4, foreignKeyProperties.Count);
            Assert.Contains(nameof(Product.SalesGLId), foreignKeyProperties);
            Assert.Contains(nameof(Product.PurchaseGLId), foreignKeyProperties);
            Assert.Contains(nameof(Product.inventoryGLId), foreignKeyProperties);
            Assert.Contains(nameof(Product.COGSGLId), foreignKeyProperties);
            Assert.Contains(
                productEntity.GetIndexes(),
                index => index.Properties.Count == 1
                    && index.Properties[0].Name == nameof(Product.ProductCode)
                    && index.IsUnique);
        }

        [Fact]
        public void ProductMetadataCodesAreRestrictedForeignKeys()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new AppDbContext(options);
            var productEntity = context.Model.FindEntityType(typeof(Product));

            Assert.NotNull(productEntity);
            var foreignKeys = productEntity!.GetForeignKeys()
                .Where(foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(ProductMetadata))
                .ToDictionary(foreignKey => foreignKey.Properties.Single().Name);

            var metadataCodeProperties = new[]
            {
                nameof(Product.BrandCode),
                nameof(Product.GroupCode),
                nameof(Product.CategoryCode),
                nameof(Product.SubGroupCode)
            };

            Assert.Equal(metadataCodeProperties.Length, foreignKeys.Count);
            foreach (var propertyName in metadataCodeProperties)
            {
                Assert.Contains(propertyName, foreignKeys.Keys);
                var foreignKey = foreignKeys[propertyName];
                Assert.Equal(nameof(ProductMetadata.Code), Assert.Single(foreignKey.PrincipalKey.Properties).Name);
                Assert.Equal(DeleteBehavior.Restrict, foreignKey.DeleteBehavior);
            }
        }

        [Fact]
        public async Task GetProductsAndCountAsyncApplyTheSameFilters()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new AppDbContext(options);
            var matchingProduct = new Product
            {
                Id = 1,
                ProductCode = "ABC-100",
                Description = "Blue Widget",
                GroupCode = "G1",
                BrandCode = "B1",
                SubGroupCode = "SG1",
                UOM = "EA",
                IsInventory = true
            };
            context.Products.AddRange(
                matchingProduct,
                new Product
                {
                    Id = 2,
                    ProductCode = "ABC-200",
                    Description = "Blue Widget",
                    GroupCode = "G1",
                    BrandCode = "B1",
                    SubGroupCode = "SG2",
                    UOM = "EA",
                    IsInventory = true
                });
            await context.SaveChangesAsync();

            var filters = new ProductFilters
            {
                ProductCode = "ABC",
                Description = "Widget",
                GroupCode = "G1",
                BrandCode = "B1",
                SubGroupCode = "SG1",
                IsInventory = true,
                IsPackage = false,
                IsAssembly = false,
                IsService = false
            };
            var repository = new ProductRepository(context);

            var products = await repository.GetProductsAsync(1, 10, filters, CancellationToken.None);
            var count = await repository.GetProductsCountAsync(filters, CancellationToken.None);

            var product = Assert.Single(products);
            Assert.Equal(matchingProduct.Id, product.Id);
            Assert.Equal(1, count);
        }
    }
}
