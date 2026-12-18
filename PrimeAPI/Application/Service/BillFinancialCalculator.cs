using PrimeAPI.Domain;
using PrimeLedger.Shared.Enums;

namespace PrimeAPI.Application.Service
{
    public static class BillFinancialCalculator
    {
        public static void RecalculateLine(BillDetail detail, LineAmountTypes lineAmountTypes)
        {
            var gross = detail.Quantity * detail.Amount;
            detail.DiscountAmount = RoundMoney(gross * detail.DiscountRate / 100m);
            var afterDiscount = gross - detail.DiscountAmount;
            if (lineAmountTypes == LineAmountTypes.INCLUSIVE)
            {
                detail.Subtotal = RoundMoney(afterDiscount / (1m + detail.TaxRate / 100m));
                detail.TaxAmount = RoundMoney(afterDiscount - detail.Subtotal);
                detail.SubtotalInclTax = RoundMoney(afterDiscount);
            }
            else
            {
                detail.Subtotal = RoundMoney(afterDiscount);
                detail.TaxAmount = RoundMoney(detail.Subtotal * detail.TaxRate / 100m);
                detail.SubtotalInclTax = RoundMoney(detail.Subtotal + detail.TaxAmount);
            }

            detail.BaseQuantity = RoundQuantity(detail.Quantity * detail.UomQuantity, 4);
        }

        public static void RecalculateHeader(BillHeader header)
        {
            var details = header.BillDetails.Where(x => !x.IsDeleted);
            header.SubTotal = details.Sum(x => x.Subtotal);
            header.TotalDiscount = details.Sum(x => x.DiscountAmount);
            header.TotalTax = details.Sum(x => x.TaxAmount);
            header.TotalAmount = details.Sum(x => x.SubtotalInclTax);
        }

        private static decimal RoundMoney(decimal value) =>
            decimal.Round(value, 4, MidpointRounding.AwayFromZero);

        private static decimal RoundQuantity(decimal value, int places) =>
            decimal.Round(value, places, MidpointRounding.AwayFromZero);
    }
}
