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
        public DbSet<JournalEntry> JournalEntries { get; set; }
        public DbSet<JournalEntryLine> JournalEntryLines { get; set; }
        public DbSet<JournalVoucherAudit> JournalVoucherAudits { get; set; }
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
        }
    }
}
