namespace PrimeAPI.Infrasfructure
{
    using Microsoft.EntityFrameworkCore;
    using PrimeAPI.Domain;
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<ProductMetadata> ProductMetadata { get; set; }

        public DbSet<TaxTreatment> TaxTreatments { get; set; }
        public DbSet<TaxRegime> TaxRegime { get; set; }
        public DbSet<GlAccount> GlAccounts { get; set; }
        public DbSet<Debtor> Debtors { get; set; }
        public DbSet<Creditor> Creditors { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ProductMetadata>(entity =>
            {
                entity.HasKey(e => e.Id);

                // Tell EF Core to store the Enum as a string/text in the DB
                entity.Property(e => e.Status)
                      .HasConversion<string>()
                      .HasMaxLength(50); // Good practice to limit the text column size

                entity.HasOne(p => p.Parent)              // navigation to parent
                     .WithMany(p => p.Children)          // navigation to children
                     .HasForeignKey(p => p.ParentId)     // FK column
                     .OnDelete(DeleteBehavior.Restrict); // prevent cascade delete

                entity.Property(e=> e.type)
                      .HasConversion<string>()
                      .HasMaxLength(50);

                // Tell the database to enforce uniqueness on the Code column
                modelBuilder.Entity<ProductMetadata>()
                    .HasIndex(p => p.Code)
                    .IsUnique();
            });

            modelBuilder.Entity<TaxTreatment>(entity =>
            {
                // Unique index to prevent exact duplicates
                entity.HasIndex(e => new { e.Code})
                      .IsUnique();

                entity.Property(e => e.Type)
                      .HasConversion<string>()
                      .HasMaxLength(10);

                // Foreign key relationship to GlAccount
                entity.HasOne(e => e.PurchaseGL)
                      .WithMany()
                      .HasForeignKey(e => e.PurchaseGLId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.SalesGL)
                      .WithMany()
                      .HasForeignKey(e => e.SalesGLId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Add check constraint via ToTable
                entity.ToTable("TaxTreatment", tb =>
                {
                    tb.HasCheckConstraint("CK_TaxTreatment_DifferentAccounts",
                        "[purchase_gl_id] <> [sales_gl_id]");
                });
                });

            modelBuilder.Entity<TaxRegime>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.CodeType)
                      .HasConversion<string>()
                      .HasMaxLength(10);

                entity.HasIndex(e => e.CodeType)
                      .HasFilter("[is_active] = 1")
                      .IsUnique()
                      .HasDatabaseName("UX_TaxRegime_Active_CodeType");
            });

            modelBuilder.Entity<GlAccount>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.AccountType)
                      .HasConversion<string>()
                      .HasMaxLength(50);
                entity.Property(e => e.NormalBalance)
                      .HasConversion<string>()
                      .HasMaxLength(6);

                entity.HasOne(e => e.ParentAccount)
                      .WithMany(e => e.ChildAccounts)
                      .HasForeignKey(e => e.ParentAccountId)
                      .OnDelete(DeleteBehavior.Restrict); // prevent cascade delete
            });

            modelBuilder.Entity<Debtor>(entity =>
            {
                entity.ToTable("debtors");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.DebtorCode).HasColumnName("debtor_code").HasMaxLength(50).IsRequired();
                entity.Property(e => e.DebtorName).HasColumnName("debtor_name").HasMaxLength(200).IsRequired();
                entity.Property(e => e.DebtorType).HasColumnName("debtor_type").HasConversion<string>().HasMaxLength(30);
                entity.Property(e => e.RelationshipType).HasColumnName("relationship_type").HasConversion<string>().HasMaxLength(30);
                entity.Property(e => e.RegistrationType).HasColumnName("registration_type").HasConversion<string>().HasMaxLength(30);
                entity.Property(e => e.CreditLimit).HasColumnName("credit_limit").HasPrecision(18, 2);
                entity.Property(e => e.CurrencyCode).HasColumnName("currency_code").HasMaxLength(3).IsRequired();
                entity.Property(e => e.ARControlAccountId).HasColumnName("ar_control_account_id");
                entity.Property(e => e.CreditTermDays).HasColumnName("credit_term_days");
                entity.Property(e => e.IsCreditAllowed).HasColumnName("is_credit_allowed");
                entity.Property(e => e.IsActive).HasColumnName("is_active");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
                entity.Property(e => e.CreatedBy).HasColumnName("created_by").HasMaxLength(100);
                entity.Property(e => e.UpdatedBy).HasColumnName("updated_by").HasMaxLength(100);
                entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
                entity.Property(e => e.ContactPerson).HasColumnName("contact_person").HasMaxLength(100);
                entity.Property(e => e.ContactNo).HasColumnName("contact_no").HasMaxLength(30);
                entity.Property(e => e.Telephone).HasColumnName("telephone").HasMaxLength(30);
                entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(200);
                entity.Property(e => e.Website).HasColumnName("website").HasMaxLength(500);
                entity.Property(e => e.TinNo).HasColumnName("tin_no").HasMaxLength(30);
                entity.Property(e => e.RegistrationNo).HasColumnName("registration_no").HasMaxLength(50);
                entity.Property(e => e.SSTRegistrationNo).HasColumnName("sst_registration_no").HasMaxLength(30);
                entity.Property(e => e.MSICCode).HasColumnName("msic_code").HasMaxLength(20);
                entity.Property(e => e.BusinessActivity).HasColumnName("business_activity").HasMaxLength(500);
                entity.Property(e => e.AddressLine1).HasColumnName("address_line_1").HasMaxLength(250);
                entity.Property(e => e.AddressLine2).HasColumnName("address_line_2").HasMaxLength(250);
                entity.Property(e => e.AddressLine3).HasColumnName("address_line_3").HasMaxLength(250);
                entity.Property(e => e.Postcode).HasColumnName("postcode").HasMaxLength(20);
                entity.Property(e => e.City).HasColumnName("city").HasMaxLength(100);
                entity.Property(e => e.State).HasColumnName("state").HasMaxLength(100);
                entity.Property(e => e.Country).HasColumnName("country").HasMaxLength(100);
                entity.HasIndex(e => e.DebtorCode).IsUnique();
                entity.HasOne(e => e.ARControlAccount).WithMany()
                    .HasForeignKey(e => e.ARControlAccountId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Creditor>(entity =>
            {
                entity.ToTable("creditors");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.CreditorCode).HasColumnName("creditor_code").HasMaxLength(50).IsRequired();
                entity.Property(e => e.CreditorName).HasColumnName("creditor_name").HasMaxLength(200).IsRequired();
                entity.Property(e => e.CreditorType).HasColumnName("creditor_type").HasConversion<string>().HasMaxLength(30);
                entity.Property(e => e.RelationshipType).HasColumnName("relationship_type").HasConversion<string>().HasMaxLength(30);
                entity.Property(e => e.RegistrationType).HasColumnName("registration_type").HasConversion<string>().HasMaxLength(30);
                entity.Property(e => e.CurrencyCode).HasColumnName("currency_code").HasMaxLength(3).IsRequired();
                entity.Property(e => e.PaymentTermDays).HasColumnName("payment_term_days");
                entity.Property(e => e.APControlAccountId).HasColumnName("ap_control_account_id");
                entity.Property(e => e.BankName).HasColumnName("bank_name").HasMaxLength(150);
                entity.Property(e => e.BankAccountName).HasColumnName("bank_account_name").HasMaxLength(200);
                entity.Property(e => e.BankAccountNo).HasColumnName("bank_account_no").HasMaxLength(50);
                entity.Property(e => e.BankCode).HasColumnName("bank_code").HasMaxLength(20);
                entity.Property(e => e.SwiftCode).HasColumnName("swift_code").HasMaxLength(20);
                entity.Property(e => e.IsActive).HasColumnName("is_active");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
                entity.Property(e => e.CreatedBy).HasColumnName("created_by").HasMaxLength(100);
                entity.Property(e => e.UpdatedBy).HasColumnName("updated_by").HasMaxLength(100);
                entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
                entity.Property(e => e.ContactPerson).HasColumnName("contact_person").HasMaxLength(100);
                entity.Property(e => e.ContactNo).HasColumnName("contact_no").HasMaxLength(30);
                entity.Property(e => e.Telephone).HasColumnName("telephone").HasMaxLength(30);
                entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(200);
                entity.Property(e => e.Website).HasColumnName("website").HasMaxLength(500);
                entity.Property(e => e.TinNo).HasColumnName("tin_no").HasMaxLength(30);
                entity.Property(e => e.RegistrationNo).HasColumnName("registration_no").HasMaxLength(50);
                entity.Property(e => e.SSTRegistrationNo).HasColumnName("sst_registration_no").HasMaxLength(30);
                entity.Property(e => e.MSICCode).HasColumnName("msic_code").HasMaxLength(20);
                entity.Property(e => e.BusinessActivity).HasColumnName("business_activity").HasMaxLength(500);
                entity.Property(e => e.AddressLine1).HasColumnName("address_line_1").HasMaxLength(250);
                entity.Property(e => e.AddressLine2).HasColumnName("address_line_2").HasMaxLength(250);
                entity.Property(e => e.AddressLine3).HasColumnName("address_line_3").HasMaxLength(250);
                entity.Property(e => e.Postcode).HasColumnName("postcode").HasMaxLength(20);
                entity.Property(e => e.City).HasColumnName("city").HasMaxLength(100);
                entity.Property(e => e.State).HasColumnName("state").HasMaxLength(100);
                entity.Property(e => e.Country).HasColumnName("country").HasMaxLength(100);
                entity.HasIndex(e => e.CreditorCode).IsUnique();
                entity.HasOne(e => e.APControlAccount).WithMany()
                    .HasForeignKey(e => e.APControlAccountId).OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
