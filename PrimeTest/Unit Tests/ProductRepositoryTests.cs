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
        public async Task GetProductsAndCountAsyncApplyTheSameFilters()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new AppDbContext(options);
            var matchingProduct = new Product
            {
                Id = Guid.NewGuid(),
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
                    Id = Guid.NewGuid(),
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
