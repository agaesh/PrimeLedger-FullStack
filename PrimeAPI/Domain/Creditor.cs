using PrimeLedger.Shared.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrimeAPI.Domain
{
    [Table("creditors")]
    public class Creditor
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("creditor_code")]
        public string CreditorCode { get; set; } = string.Empty;

        [Column("creditor_name")]
        public string CreditorName { get; set; } = string.Empty;

        [Column("creditor_type")]
        public CreditorType CreditorType { get; set; }

        [Column("relationship_type")]
        public RelationshipType RelationshipType { get; set; }

        [Column("contact_person")]
        public string? ContactPerson { get; set; }
        [Column("contact_no")]
        public string? ContactNo { get; set; }
        [Column("telephone")]
        public string? Telephone { get; set; }
        [Column("email")]
        public string? Email { get; set; }
        [Column("website")]
        public string? Website { get; set; }
        [Column("tin_no")]
        public string? TinNo { get; set; }
        [Column("registration_type")]
        public RegistrationType? RegistrationType { get; set; }
        [Column("registration_no")]
        public string? RegistrationNo { get; set; }
        [Column("sst_registration_no")]
        public string? SSTRegistrationNo { get; set; }
        [Column("msic_code")]
        public string? MSICCode { get; set; }
        [Column("business_activity")]
        public string? BusinessActivity { get; set; }
        [Column("address_line_1")]
        public string? AddressLine1 { get; set; }
        [Column("address_line_2")]
        public string? AddressLine2 { get; set; }
        [Column("address_line_3")]
        public string? AddressLine3 { get; set; }
        [Column("postcode")]
        public string? Postcode { get; set; }
        [Column("city")]
        public string? City { get; set; }
        [Column("state")]
        public string? State { get; set; }
        [Column("country")]
        public string? Country { get; set; }
        [Column("currency_code")]
        public string CurrencyCode { get; set; } = "MYR";
        [Column("payment_term_days")]
        public int PaymentTermDays { get; set; }
        [Column("ap_control_account_id")]
        public int APControlAccountId { get; set; }
        [Column("bank_name")]
        public string? BankName { get; set; }
        [Column("bank_account_name")]
        public string? BankAccountName { get; set; }
        [Column("bank_account_no")]
        public string? BankAccountNo { get; set; }
        [Column("bank_code")]
        public string? BankCode { get; set; }
        [Column("swift_code")]
        public string? SwiftCode { get; set; }
        [Column("is_active")]
        public bool IsActive { get; set; } = true;
        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }
        [Column("created_by")]
        public string? CreatedBy { get; set; }
        [Column("updated_by")]
        public string? UpdatedBy { get; set; }
        [Column("is_deleted")]
        public bool IsDeleted { get; set; }

        public GlAccount? APControlAccount { get; set; }
    }
}
