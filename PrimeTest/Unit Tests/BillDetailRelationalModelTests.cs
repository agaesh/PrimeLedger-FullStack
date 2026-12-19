using Microsoft.EntityFrameworkCore;
using PrimeAPI.Domain;
using PrimeAPI.Infrasfructure;

namespace PrimeTest;

public class BillDetailRelationalModelTests
{
    [Fact]
    public void ReferenceTypeAndDocumentTypeUseMatchingColumnLengths()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer("Server=localhost;Database=PrimeLedger;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;

        using var context = new AppDbContext(options);
        var entityType = context.Model.FindEntityType(typeof(BillDetail));
        Assert.NotNull(entityType);

        var documentType = entityType.FindProperty(nameof(BillDetail.DocumentType));
        var referenceType = entityType.FindProperty(nameof(BillDetail.RefType));
        Assert.NotNull(documentType);
        Assert.NotNull(referenceType);
        Assert.Equal(documentType.GetMaxLength(), referenceType.GetMaxLength());
        Assert.Equal(10, referenceType.GetMaxLength());
    }
}
