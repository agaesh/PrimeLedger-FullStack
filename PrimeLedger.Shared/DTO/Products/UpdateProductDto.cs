using System.ComponentModel.DataAnnotations;

namespace PrimeLedger.Shared.DTO.Products
{
    public sealed class UpdateProductDto
    {
        [Required, StringLength(50)]
        public string ProductCode { get; set; } = string.Empty;

        [Required, StringLength(255)]
        public string Description { get; set; } = string.Empty;

        [StringLength(50)]
        public string? GroupCode { get; set; }

        [StringLength(50)]
        public string? BrandCode { get; set; }

        [StringLength(50)]
        public string? SubGroupCode { get; set; }

        [StringLength(50)]
        public string? CategoryCode { get; set; }

        [Required, StringLength(20)]
        public string UOM { get; set; } = string.Empty;

        public bool IsInventory { get; set; }
        public bool IsService { get; set; }
        public bool IsAssembly { get; set; }
        public bool IsPackage { get; set; }
        public bool IsDeposit { get; set; }
        public bool IsTaxable { get; set; }

        [StringLength(30)]
        public string? TaxCode { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999.99")]
        public decimal SellingPrice { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999.99")]
        public decimal CostPrice { get; set; }
    }
}
