using PrimeLedger.Shared.Enums;

namespace PrimeAPI.Application.DTOs.Debtor
{
    public class DebtorCreateDTO
    {
        public string DebtorCode { get; set; } = string.Empty;
        public string DebtorName { get; set; } = string.Empty;
        public DebtorType DebtorType { get; set; }
        public RelationshipType RelationshipType { get; set; }
        public string? ContactPerson { get; set; }
        public string? ContactNo { get; set; }
        public string? Telephone { get; set; }
        public string? Email { get; set; }
        public string? Website { get; set; }
        public string? TinNo { get; set; }
        public RegistrationType? RegistrationType { get; set; }
        public string? RegistrationNo { get; set; }
        public string? SSTRegistrationNo { get; set; }
        public string? MSICCode { get; set; }
        public string? BusinessActivity { get; set; }
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? AddressLine3 { get; set; }
        public string? Postcode { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string CurrencyCode { get; set; } = "MYR";
        public decimal CreditLimit { get; set; }
        public int CreditTermDays { get; set; }
        public int ARControlAccountId { get; set; }
        public bool IsCreditAllowed { get; set; } = true;
        public bool IsActive { get; set; } = true;
    }
}
