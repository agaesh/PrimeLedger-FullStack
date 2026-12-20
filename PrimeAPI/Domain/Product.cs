using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace PrimeAPI.Domain
{
    public class Product
    {
        [Column("id")]
        public Guid Id { get; set; }
        [Column("product_code", TypeName = "varchar(50)")]
        public string ProductCode { get; set; } = string.Empty;
        [Column("description", TypeName = "varchar(255)")]
        public string Description { get; set; } = string.Empty;
        [Column("group_code", TypeName = "varchar(50)")]
        public string? GroupCode { get; set; }
        [Column("brand_code", TypeName = "varchar(50)")]
        public string? BrandCode { get; set; }
        [Column("sub_group_code", TypeName = "varchar(50)")]
        public string? SubGroupCode { get; set; }
        [Column("category_code", TypeName = "varchar(50)")]
        public string? CategoryCode { get; set; }
        [Column("uom", TypeName = "varchar(50)")]
        public string UOM { get; set; } = string.Empty;
        [Column("is_inventory", TypeName = "bit")]
        public bool IsInventory { get; set; }
        [Column("is_service", TypeName = "bit")]
        public bool IsService { get; set; }
        [Column("is_assembly", TypeName = "bit")]
        public bool IsAssembly { get; set; }
        [Column("is_package", TypeName = "bit")]
        public bool IsPackage { get; set; }
        [Column("is_deposit", TypeName = "bit")]
        public bool IsDeposit { get; set; }
        [Column("is_taxable", TypeName = "bit")]
        public bool IsTaxable { get; set; }
        [Column("tax_code", TypeName = "varchar(50)")]
        public string? TaxCode { get; set; }
        [Column("selling_price", TypeName = "decimal(18,2)")]
        public decimal SellingPrice { get; set; }
        [Column("cost_price", TypeName = "decimal(18,2)")]
        public decimal CostPrice { get; set; }
        [Column("is_active", TypeName = "bit")]
        public bool IsActive { get; set; } = true;

        [Column("sales_gl_id", TypeName = "int")]
        public int? SalesGLId {get; set;}
        [Column("purchase_gl_id", TypeName = "int")]
        public int? PurchaseGLId {get; set;}

        [Column("inventory_gl_id", TypeName = "int")]
        public int? inventoryGLId {get; set;}

        [Column("cogs_gl_id", TypeName = "int")]
        public int? COGSGLId {get; set;}

        [Column("created_at", TypeName = "datetime2")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        [Column("updated_at", TypeName = "datetime2")]
        public DateTime? UpdatedAt { get; set; }
    }
}
