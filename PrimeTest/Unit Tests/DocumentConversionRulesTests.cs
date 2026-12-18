using PrimeAPI.Application.Service;
using PrimeLedger.Shared.Enums;

namespace PrimeTest.UnitTests
{
    public class DocumentConversionRulesTests
    {
        [Theory]
        [InlineData(DocumentType.PO, DocumentType.PO)]
        [InlineData(DocumentType.SO, DocumentType.SO)]
        [InlineData(DocumentType.PO, DocumentType.INV)]
        [InlineData(DocumentType.SO, DocumentType.INV)]
        public void IsAllowed_RejectsInvalidSourceToTargetConversions(
            DocumentType target,
            DocumentType source)
        {
            Assert.False(DocumentConversionRules.IsAllowed(target, source));
        }

        [Theory]
        [InlineData(DocumentType.INV, DocumentType.PO)]
        [InlineData(DocumentType.INV, DocumentType.SO)]
        public void IsAllowed_AcceptsInvoiceFromPurchaseOrSalesOrder(
            DocumentType target,
            DocumentType source)
        {
            Assert.True(DocumentConversionRules.IsAllowed(target, source));
        }

        [Theory]
        [InlineData(DocumentType.PO)]
        [InlineData(DocumentType.SO)]
        [InlineData(DocumentType.INV)]
        public void IsAllowed_AcceptsMissingSource(DocumentType target)
        {
            Assert.True(DocumentConversionRules.IsAllowed(target, null));
        }
    }
}
