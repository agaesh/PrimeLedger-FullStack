namespace PrimeAPI.Infrasfructure
{
    using Microsoft.EntityFrameworkCore;
    using PrimeAPI.Domain;
    using PrimeAPI.Infrastructure.Configurations;
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<ProductMetadata> ProductMetadata { get; set; }
        public DbSet<Product> Products { get; set; }

        public DbSet<TaxTreatment> TaxTreatments { get; set; }
        public DbSet<TaxRegime> TaxRegime { get; set; }
        public DbSet<GlAccount> GlAccounts { get; set; }
        public DbSet<Debtor> Debtors { get; set; }
        public DbSet<Creditor> Creditors { get; set; }
        public DbSet<BillDetail> BillDetails { get; set; }
        public DbSet<Uom> Uoms { get; set; }
        public DbSet<ProductUom> ProductUoms { get; set; }
        public DbSet<BillHeader> BillHeaders { get; set; }
        public DbSet<POHeader> POHeaders { get; set; }
        public DbSet<JournalEntry> JournalEntries { get; set; }
        public DbSet<JournalEntryLine> JournalEntryLines { get; set; }
        public DbSet<JournalVoucherAudit> JournalVoucherAudits { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new ProductConfiguration());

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

            modelBuilder.Entity<Uom>(entity =>
            {
                entity.ToTable("uoms");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
                entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
                entity.Property(e => e.IsActive).HasColumnName("is_active");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
                entity.HasIndex(e => e.Code).IsUnique();
            });

            modelBuilder.Entity<ProductUom>(entity =>
            {
                entity.ToTable("product_uoms");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ProductId).HasColumnName("product_id");
                entity.Property(e => e.UomId).HasColumnName("uom_id");
                entity.Property(e => e.ConversionFactor).HasColumnName("conversion_factor").HasPrecision(18, 6);
                entity.Property(e => e.IsActive).HasColumnName("is_active");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
                entity.HasIndex(e => new { e.ProductId, e.UomId }).IsUnique();
                entity.HasOne(e => e.Product).WithMany()
                    .HasForeignKey(e => e.ProductId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.Uom).WithMany()
                    .HasForeignKey(e => e.UomId).OnDelete(DeleteBehavior.Restrict);
                entity.ToTable("product_uoms", table =>
                    table.HasCheckConstraint("CK_product_uoms_conversion_factor", "[conversion_factor] > 0"));
            });

            modelBuilder.Entity<BillDetail>(entity =>
            {
                entity.ToTable("bill_details");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.DocId).HasColumnName("doc_id");
                entity.Property(e => e.DocType).HasColumnName("doc_type").HasMaxLength(50);
                entity.Property(e => e.DocumentType).HasColumnName("document_type").HasConversion<string>().HasMaxLength(10);
                entity.Property(e => e.RefType).HasColumnName("ref_type").HasConversion<string>().HasMaxLength(10);
                entity.Property(e => e.RefId).HasColumnName("ref_id");
                entity.Property(e => e.RefDetailId).HasColumnName("ref_detail_id");
                entity.Property(e => e.ProductId).HasColumnName("product_id");
                entity.Property(e => e.ProductUomId).HasColumnName("product_uom_id");
                entity.Property(e => e.UomId).HasColumnName("uom_id");
                entity.Property(e => e.TaxId).HasColumnName("tax_id");
                entity.Property(e => e.AccountId).HasColumnName("account_id");
                entity.Property(e => e.UomQuantity).HasColumnName("uom_quantity").HasPrecision(18, 6);
                entity.Property(e => e.Quantity).HasColumnName("quantity").HasPrecision(18, 4);
                entity.Property(e => e.BaseQuantity).HasColumnName("base_quantity").HasPrecision(18, 4);
                entity.Property(e => e.Amount).HasColumnName("amount").HasPrecision(19, 4);
                entity.Property(e => e.DiscountRate).HasColumnName("discount_rate").HasPrecision(9, 4);
                entity.Property(e => e.DiscountAmount).HasColumnName("discount_amount").HasPrecision(19, 4);
                entity.Property(e => e.Subtotal).HasColumnName("subtotal").HasPrecision(19, 4);
                entity.Property(e => e.TaxRate).HasColumnName("tax_rate").HasPrecision(9, 4);
                entity.Property(e => e.TaxAmount).HasColumnName("tax_amount").HasPrecision(19, 4);
                entity.Property(e => e.SubtotalInclTax).HasColumnName("subtotal_incl_tax").HasPrecision(19, 4);
                entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(500);
                entity.Property(e => e.Remarks).HasColumnName("remarks").HasMaxLength(1000);
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
                entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
                entity.HasIndex(e => new { e.DocId, e.DocumentType }).HasDatabaseName("ix_bill_details_doc_id_document_type");
                entity.HasIndex(e => new { e.RefId, e.RefType }).HasDatabaseName("ix_bill_details_ref_id_ref_type");
                entity.HasIndex(e => e.ProductId).HasDatabaseName("ix_bill_details_product_id");
                entity.HasIndex(e => e.ProductUomId).HasDatabaseName("ix_bill_details_product_uom_id");
                entity.HasIndex(e => new { e.RefDetailId, e.RefId, e.RefType })
                    .HasDatabaseName("ix_bill_details_ref_detail_id_ref_id_ref_type");
                entity.HasAlternateKey(e => new { e.Id, e.DocId, e.DocumentType })
                    .HasName("ak_bill_details_id_doc_id_document_type");
                entity.HasOne(e => e.Product).WithMany()
                    .HasForeignKey(e => e.ProductId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.ProductUom).WithMany()
                    .HasForeignKey(e => e.ProductUomId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.Uom).WithMany()
                    .HasForeignKey(e => e.UomId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.Tax).WithMany()
                    .HasForeignKey(e => e.TaxId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.Account).WithMany()
                    .HasForeignKey(e => e.AccountId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.SourceBillHeader).WithMany()
                    .HasForeignKey(e => new { e.RefId, e.RefType })
                    .HasPrincipalKey(e => new { e.Id, e.DocumentType })
                    .HasConstraintName("fk_bill_details_source_document")
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.SourceDetail).WithMany()
                    .HasForeignKey(e => new { e.RefDetailId, e.RefId, e.RefType })
                    .HasPrincipalKey(e => new { e.Id, e.DocId, e.DocumentType })
                    .HasConstraintName("fk_bill_details_source_detail")
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.BillHeader).WithMany(e => e.BillDetails)
                    .HasForeignKey(e => new { e.DocId, e.DocumentType })
                    .HasPrincipalKey(e => new { e.Id, e.DocumentType })
                    .HasConstraintName("fk_bill_details_bill_header")
                    .OnDelete(DeleteBehavior.Restrict);
                entity.ToTable("bill_details", table =>
                {
                    table.HasCheckConstraint(
                        "ck_bill_details_reference_pair",
                        "([ref_id] IS NULL AND [ref_type] IS NULL) OR ([ref_id] IS NOT NULL AND [ref_type] IS NOT NULL)");
                    table.HasCheckConstraint(
                        "ck_bill_details_reference_not_same_type",
                        "[ref_type] IS NULL OR [document_type] <> [ref_type]");
                    table.HasCheckConstraint(
                        "ck_bill_details_ref_detail_requires_document",
                        "[ref_detail_id] IS NULL OR ([ref_id] IS NOT NULL AND [ref_type] IS NOT NULL)");
                    table.HasCheckConstraint("ck_bill_details_quantity", "[quantity] > 0");
                    table.HasCheckConstraint("ck_bill_details_uom_quantity", "[uom_quantity] > 0");
                    table.HasCheckConstraint("ck_bill_details_discount_rate", "[discount_rate] >= 0 AND [discount_rate] <= 100");
                    table.HasCheckConstraint("ck_bill_details_tax_rate", "[tax_rate] >= 0 AND [tax_rate] <= 100");
                });
            });

            modelBuilder.Entity<BillHeader>(entity =>
            {
                entity.ToTable("bill_header", table =>
                {
                    table.HasCheckConstraint("ck_bill_header_exchange_rate", "[exchange_rate] > 0");
                    table.HasCheckConstraint("ck_bill_header_contact_id", "[contact_id] > 0");
                    table.HasCheckConstraint(
                        "ck_bill_header_due_date",
                        "[due_date] IS NULL OR [due_date] >= [document_date]");
                });
                entity.HasKey(e => e.Id).HasName("pk_bill_header");
                entity.HasAlternateKey(e => new { e.Id, e.DocumentType })
                    .HasName("ak_bill_header_id_document_type");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.DocumentNumber).HasColumnName("document_number").HasMaxLength(50).IsRequired();
                entity.Property(e => e.DocumentType).HasColumnName("document_type").HasConversion<string>().HasMaxLength(10);
                entity.Property(e => e.DocumentDate).HasColumnName("document_date").HasColumnType("date");
                entity.Property(e => e.DueDate).HasColumnName("due_date").HasColumnType("date");
                entity.Property(e => e.ContactId).HasColumnName("contact_id");
                entity.Property(e => e.ReferenceNumber).HasColumnName("reference_number").HasMaxLength(100);
                entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
                entity.Property(e => e.CurrencyCode).HasColumnName("currency_code").HasMaxLength(3).IsRequired();
                entity.Property(e => e.ExchangeRate).HasColumnName("exchange_rate").HasPrecision(19, 6);
                entity.Property(e => e.LineAmountTypes).HasColumnName("line_amount_types").HasConversion<string>().HasMaxLength(20);
                entity.Property(e => e.SubTotal).HasColumnName("subtotal").HasPrecision(19, 4);
                entity.Property(e => e.TotalDiscount).HasColumnName("total_discount").HasPrecision(19, 4);
                entity.Property(e => e.TotalTax).HasColumnName("total_tax").HasPrecision(19, 4);
                entity.Property(e => e.TotalAmount).HasColumnName("total_amount").HasPrecision(19, 4);
                entity.Property(e => e.Remarks).HasColumnName("remarks").HasMaxLength(1000);
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
                entity.HasIndex(e => e.DocumentNumber)
                    .IsUnique()
                    .HasDatabaseName("ux_bill_header_document_number");
            });

            modelBuilder.Entity<POHeader>(entity =>
            {
                entity.ToTable("purchase_order_header", table =>
                {
                    table.HasCheckConstraint(
                        "ck_purchase_order_header_document_type",
                        "[document_type] = 'PO'");
                });
                entity.HasKey(e => e.Id).HasName("pk_purchase_order_header");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.BillHeaderId).HasColumnName("bill_header_id");
                entity.Property(e => e.DocumentType).HasColumnName("document_type").HasConversion<string>().HasMaxLength(10);
                entity.Property(e => e.ExpectedDeliveryDate).HasColumnName("expected_delivery_date").HasColumnType("date");
                entity.Property(e => e.ExpectedArrivalDate).HasColumnName("expected_arrival_date").HasColumnType("date");
                entity.Property(e => e.DeliveryAddress).HasColumnName("delivery_address").HasMaxLength(1000);
                entity.Property(e => e.AttentionTo).HasColumnName("attention_to").HasMaxLength(200);
                entity.Property(e => e.Telephone).HasColumnName("telephone").HasMaxLength(30);
                entity.Property(e => e.DeliveryInstructions).HasColumnName("delivery_instructions").HasMaxLength(1000);
                entity.HasIndex(e => new { e.BillHeaderId, e.DocumentType })
                    .IsUnique()
                    .HasDatabaseName("ux_purchase_order_header_bill_header_id_document_type");
                entity.HasOne(e => e.BillHeader).WithOne(e => e.POHeader)
                    .HasForeignKey<POHeader>(e => new { e.BillHeaderId, e.DocumentType })
                    .HasPrincipalKey<BillHeader>(e => new { e.Id, e.DocumentType })
                    .HasConstraintName("fk_purchase_order_header_bill_header")
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<JournalEntryLine>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.ToTable("JournalEntryLine", table =>
                {
                    table.HasCheckConstraint(
                        "CK_JournalEntryLine_OneSidedAmount",
                        "([debit] >= 0 AND [credit] >= 0) AND " +
                        "(([debit] > 0 AND [credit] = 0) OR ([credit] > 0 AND [debit] = 0))");
                });

                entity.Property(e => e.Debit)
                      .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Credit)
                      .HasColumnType("decimal(18, 2)");

                entity.HasOne(e => e.JournalEntry)
                      .WithMany(e => e.Lines)
                      .HasForeignKey(e => e.JournalEntryId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Account)
                      .WithMany()
                      .HasForeignKey(e => e.AccountId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<JournalEntry>(entity =>
            {
                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("SYSUTCDATETIME()");

                entity.Property(e => e.EntryNumber)
                      .HasMaxLength(15);

                entity.HasIndex(e => e.EntryNumber)
                      .IsUnique();

                entity.Property(e => e.Status)
                      .HasConversion(
                          status => status.ToString().ToUpperInvariant(),
                          status => Enum.Parse<JournalVoucherStatus>(status, true))
                      .HasMaxLength(20)
                      .HasDefaultValue(JournalVoucherStatus.Draft)
                      .HasSentinel((JournalVoucherStatus)0);

                entity.Property(e => e.UpdatedAt)
                      .HasDefaultValueSql("SYSUTCDATETIME()");

                entity.Property(e => e.RowVersion)
                      .IsRowVersion();

                entity.HasIndex(e => e.ReversalJournalVoucherId)
                      .IsUnique()
                      .HasFilter("[reversal_journal_voucher_id] IS NOT NULL");

                entity.HasIndex(e => e.ReversedJournalVoucherId)
                      .IsUnique()
                      .HasFilter("[reversed_journal_voucher_id] IS NOT NULL");

                entity.HasOne(e => e.ReversalJournalVoucher)
                      .WithMany()
                      .HasForeignKey(e => e.ReversalJournalVoucherId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.ReversedJournalVoucher)
                      .WithMany()
                      .HasForeignKey(e => e.ReversedJournalVoucherId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<JournalVoucherAudit>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Action)
                      .HasConversion(
                          action => action.ToString().ToUpperInvariant(),
                          action => Enum.Parse<JournalVoucherAuditAction>(action, true))
                      .HasMaxLength(32);

                entity.Property(e => e.OccurredAtUtc)
                      .HasDefaultValueSql("SYSUTCDATETIME()");

                entity.HasOne(e => e.JournalEntry)
                      .WithMany(e => e.AuditTrail)
                      .HasForeignKey(e => e.JournalEntryId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.ApplyConfiguration(new ProductUOMConfiguration());
        
        }
    }
}
