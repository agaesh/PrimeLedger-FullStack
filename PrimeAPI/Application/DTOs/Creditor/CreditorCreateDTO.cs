using PrimeLedger.Shared.Enums;

namespace PrimeAPI.Application.DTOs.Creditor
{
    public class CreditorCreateDTO
    {
        public string CreditorCode { get; set; } = string.Empty;
        public string CreditorName { get; set; } = string.Empty;
        public CreditorType CreditorType { get; set; }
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
        public int PaymentTermDays { get; set; }
        public int APControlAccountId { get; set; }
        public string? BankName { get; set; }
        public string? BankAccountName { get; set; }
        public string? BankAccountNo { get; set; }
        public string? BankCode { get; set; }
        public string? SwiftCode { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
