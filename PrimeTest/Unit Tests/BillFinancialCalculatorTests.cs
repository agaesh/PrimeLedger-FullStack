using PrimeAPI.Application.Service;
using PrimeAPI.Domain;
using PrimeLedger.Shared.Enums;

namespace PrimeTest.UnitTests
{
    public class BillFinancialCalculatorTests
    {
        [Fact]
        public void RecalculateLine_PreservesFourDecimalPrecisionForExclusiveTax()
        {
            var detail = new BillDetail
            {
                Quantity = 1.2345m,
                Amount = 2.3456m,
                DiscountRate = 0m,
                TaxRate = 6m,
                UomQuantity = 1m
            };

            BillFinancialCalculator.RecalculateLine(detail, LineAmountTypes.EXCLUSIVE);

            Assert.Equal(2.8956m, detail.Subtotal);
            Assert.Equal(0.1737m, detail.TaxAmount);
            Assert.Equal(3.0693m, detail.SubtotalInclTax);
            Assert.Equal(1.2345m, detail.BaseQuantity);
        }

        [Fact]
        public void RecalculateLine_ExtractsTaxFromInclusiveAmount()
        {
            var detail = new BillDetail
            {
                Quantity = 1m,
                Amount = 106m,
                DiscountRate = 0m,
                TaxRate = 6m,
                UomQuantity = 1m
            };

            BillFinancialCalculator.RecalculateLine(detail, LineAmountTypes.INCLUSIVE);

            Assert.Equal(100m, detail.Subtotal);
            Assert.Equal(6m, detail.TaxAmount);
            Assert.Equal(106m, detail.SubtotalInclTax);
        }

        [Fact]
        public void RecalculateHeader_SumsOnlyNonDeletedDetailTotals()
        {
            var header = new BillHeader();
            header.BillDetails.Add(new BillDetail
            {
                Subtotal = 10.1234m,
                DiscountAmount = 1.0001m,
                TaxAmount = 0.5001m,
                SubtotalInclTax = 9.6234m
            });
            header.BillDetails.Add(new BillDetail
            {
                Subtotal = 100m,
                DiscountAmount = 0m,
                TaxAmount = 0m,
                SubtotalInclTax = 100m,
                IsDeleted = true
            });

            BillFinancialCalculator.RecalculateHeader(header);

            Assert.Equal(10.1234m, header.SubTotal);
            Assert.Equal(1.0001m, header.TotalDiscount);
            Assert.Equal(0.5001m, header.TotalTax);
            Assert.Equal(9.6234m, header.TotalAmount);
        }
    }
}
