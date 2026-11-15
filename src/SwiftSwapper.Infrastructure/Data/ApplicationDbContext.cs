using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using SwiftSwapper.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using SwiftSwapper.Core.Entities;

namespace SwiftSwapper.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<UserProfile> UserProfiles { get; set; }

        // Supporting currency table
        public DbSet<Currency> Currencies { get; set; }

        // Exchange configuration
        public DbSet<ExchangeRate> ExchangeRates { get; set; }
        public DbSet<CommissionRate> CommissionRates { get; set; }

        // Customer payment methods
        public DbSet<RecipientPaymentMethod> RecipientPaymentMethods { get; set; }

        // Liquidity management
        public DbSet<Liquidity> Liquidity { get; set; }
        public DbSet<LiquidityTransaction> LiquidityTransactions { get; set; }

        // Orders
        public DbSet<ExchangeOrder> Orders { get; set; }
        public DbSet<OrderRecipientSnapshot> OrderRecipientSnapshots { get; set; }
        public DbSet<OrderStatusHistory> OrderStatusHistory { get; set; }
        public DbSet<PaymentProof> PaymentProofs { get; set; }

        // Identity verification and files
        public DbSet<IdentityVerification> IdentityVerifications { get; set; }
        public DbSet<StoredFile> StoredFiles { get; set; }

        // Notifications
        public DbSet<NotificationPreference> NotificationPreferences { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        // Audit
        public DbSet<AuditLog> AuditLogs { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User profile linked to ASP.NET Core Identity
            modelBuilder.Entity<UserProfile>()
                .ToTable("Users");

            modelBuilder.Entity<UserProfile>()
                .HasKey(u => u.UserKey);

            modelBuilder.Entity<UserProfile>()
                .HasOne<ApplicationUser>()
                .WithOne()
                .HasForeignKey<UserProfile>(u => u.UserKey)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserProfile>()
                .HasIndex(u => u.PublicUserId)
                .IsUnique();

            // Currency
            modelBuilder.Entity<Currency>()
                .HasKey(c => c.Code);


            modelBuilder.Entity<Currency>().HasData(
    new Currency
    {
        Code = "BWP",
        Name = "Botswana Pula",
        Symbol = "P",
        IsActive = true
    },
    new Currency
    {
        Code = "RUB",
        Name = "Russian Ruble",
        Symbol = "₽",
        IsActive = true
    }
);

            modelBuilder.Entity<ExchangeRate>().HasData(
    new ExchangeRate
    {
        RateRecordId = 1,
        CurrencyPair = "BWPRUB",
        FromCurrency = "BWP",
        ToCurrency = "RUB",
        Rate = 5.02m,
        UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
        UpdatedBy = null,
        IsActive = true
    }
);

            modelBuilder.Entity<Liquidity>().HasData(
    new Liquidity
    {
        LiquidityId = 1,
        Currency = "BWP",
        AvailableBalance = 0m,
        UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
    },
    new Liquidity
    {
        LiquidityId = 2,
        Currency = "RUB",
        AvailableBalance = 0m,
        UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
    }
);

            // Currency relationships

            modelBuilder.Entity<Liquidity>()
                .HasOne<Currency>()
                .WithMany()
                .HasForeignKey(l => l.Currency)
                .HasPrincipalKey(c => c.Code)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ExchangeRate>()
                .HasOne<Currency>()
                .WithMany()
                .HasForeignKey(r => r.FromCurrency)
                .HasPrincipalKey(c => c.Code)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ExchangeRate>()
                .HasOne<Currency>()
                .WithMany()
                .HasForeignKey(r => r.ToCurrency)
                .HasPrincipalKey(c => c.Code)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CommissionRate>()
                .HasOne<Currency>()
                .WithMany()
                .HasForeignKey(c => c.Currency)
                .HasPrincipalKey(c => c.Code)
                .OnDelete(DeleteBehavior.Restrict);

            // Order relationships

            modelBuilder.Entity<ExchangeOrder>()
                .HasOne<UserProfile>()
                .WithMany()
                .HasForeignKey(o => o.UserKey)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ExchangeOrder>()
                .HasOne<ExchangeRate>()
                .WithMany()
                .HasForeignKey(o => o.RateRecordId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ExchangeOrder>()
                .HasOne<CommissionRate>()
                .WithMany()
                .HasForeignKey(o => o.CommissionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Public order ID must be unique
            modelBuilder.Entity<ExchangeOrder>()
                .HasIndex(o => o.PublicOrderId)
                .IsUnique();

            // Exchange order currency relationships

            modelBuilder.Entity<ExchangeOrder>()
                .HasOne<Currency>()
                .WithMany()
                .HasForeignKey(o => o.FromCurrency)
                .HasPrincipalKey(c => c.Code)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ExchangeOrder>()
                .HasOne<Currency>()
                .WithMany()
                .HasForeignKey(o => o.ToCurrency)
                .HasPrincipalKey(c => c.Code)
                .OnDelete(DeleteBehavior.Restrict);



            // Recipient payment method relationship

            modelBuilder.Entity<RecipientPaymentMethod>()
                .HasOne<UserProfile>()
                .WithMany()
                .HasForeignKey(r => r.UserKey)
                .OnDelete(DeleteBehavior.Restrict);

            // Liquidity transaction relationships

            modelBuilder.Entity<LiquidityTransaction>()
                .HasOne<Liquidity>()
                .WithMany()
                .HasForeignKey(t => t.LiquidityId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LiquidityTransaction>()
                .HasOne<ExchangeOrder>()
                .WithMany()
                .HasForeignKey(t => t.OrderKey)
                .OnDelete(DeleteBehavior.Restrict);

            // One liquidity balance per currency
            modelBuilder.Entity<Liquidity>()
                .HasIndex(l => l.Currency)
                .IsUnique();


            // Order recipient snapshot relationship

            modelBuilder.Entity<OrderRecipientSnapshot>()
                .HasOne<ExchangeOrder>()
                .WithOne()
                .HasForeignKey<OrderRecipientSnapshot>(s => s.OrderKey)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderRecipientSnapshot>()
                .HasIndex(s => s.OrderKey)
                .IsUnique();

            // Order status history relationship

            modelBuilder.Entity<OrderStatusHistory>()
                .HasOne<ExchangeOrder>()
                .WithMany()
                .HasForeignKey(h => h.OrderKey)
                .OnDelete(DeleteBehavior.Restrict);

            // Payment proof relationships

            modelBuilder.Entity<PaymentProof>()
                .HasOne<ExchangeOrder>()
                .WithMany()
                .HasForeignKey(p => p.OrderKey)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PaymentProof>()
                .HasOne<StoredFile>()
                .WithMany()
                .HasForeignKey(p => p.StoredFileId)
                .OnDelete(DeleteBehavior.Restrict);

            // Identity verification relationships

            modelBuilder.Entity<IdentityVerification>()
                .HasOne<UserProfile>()
                .WithMany()
                .HasForeignKey(v => v.UserKey)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<IdentityVerification>()
                .HasOne<StoredFile>()
                .WithMany()
                .HasForeignKey(v => v.StoredFileId)
                .OnDelete(DeleteBehavior.Restrict);

            // Stored file relationship

            modelBuilder.Entity<StoredFile>()
                .HasOne<UserProfile>()
                .WithMany()
                .HasForeignKey(f => f.UploadedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // Notification relationships

            modelBuilder.Entity<Notification>()
                .HasOne<UserProfile>()
                .WithMany()
                .HasForeignKey(n => n.UserKey)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<NotificationPreference>()
                .HasOne<UserProfile>()
                .WithOne()
                .HasForeignKey<NotificationPreference>(p => p.UserKey)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<NotificationPreference>()
                .HasIndex(p => p.UserKey)
                .IsUnique();

            // Audit log relationship

            modelBuilder.Entity<AuditLog>()
                .HasOne<UserProfile>()
                .WithMany()
                .HasForeignKey(a => a.UserKey)
                .OnDelete(DeleteBehavior.Restrict);



            // Exchange rate precision
            modelBuilder.Entity<ExchangeRate>()
                .Property(r => r.Rate)
                .HasPrecision(18, 8);

            // Commission percentage precision
            modelBuilder.Entity<CommissionRate>()
                .Property(c => c.CommissionPercentage)
                .HasPrecision(5, 2);

            // Liquidity precision
            modelBuilder.Entity<Liquidity>()
                .Property(l => l.AvailableBalance)
                .HasPrecision(18, 2);

            modelBuilder.Entity<LiquidityTransaction>()
                .Property(t => t.Amount)
                .HasPrecision(18, 2);

            // Order financial precision
            modelBuilder.Entity<ExchangeOrder>()
                .Property(o => o.AmountSent)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ExchangeOrder>()
                .Property(o => o.ExchangeRate)
                .HasPrecision(18, 8);

            modelBuilder.Entity<ExchangeOrder>()
                .Property(o => o.GrossPayout)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ExchangeOrder>()
                .Property(o => o.CommissionPercentage)
                .HasPrecision(5, 2);

            modelBuilder.Entity<ExchangeOrder>()
                .Property(o => o.CommissionAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ExchangeOrder>()
                .Property(o => o.FinalPayout)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ExchangeOrder>()
                .Property(o => o.LimitAmountBWP)
                .HasPrecision(18, 2);


            // Currency field lengths

            modelBuilder.Entity<Currency>()
                .Property(c => c.Code)
                .HasMaxLength(3);

            modelBuilder.Entity<Currency>()
                .Property(c => c.Name)
                .HasMaxLength(50);

            modelBuilder.Entity<Currency>()
                .Property(c => c.Symbol)
                .HasMaxLength(5);

            // Exchange rate field lengths

            modelBuilder.Entity<ExchangeRate>()
                .Property(r => r.CurrencyPair)
                .HasMaxLength(6);

            modelBuilder.Entity<ExchangeRate>()
                .Property(r => r.FromCurrency)
                .HasMaxLength(3);

            modelBuilder.Entity<ExchangeRate>()
                .Property(r => r.ToCurrency)
                .HasMaxLength(3);

            // User profile field lengths

            modelBuilder.Entity<UserProfile>()
                .Property(u => u.PublicUserId)
                .HasMaxLength(8);

            modelBuilder.Entity<UserProfile>()
                .Property(u => u.FirstName)
                .HasMaxLength(100);

            modelBuilder.Entity<UserProfile>()
                .Property(u => u.Surname)
                .HasMaxLength(100);

            modelBuilder.Entity<UserProfile>()
                .Property(u => u.Nationality)
                .HasMaxLength(60);

            modelBuilder.Entity<UserProfile>()
                .Property(u => u.AccountStatus)
                .HasMaxLength(20);

            // Daily limit precision

            modelBuilder.Entity<UserProfile>()
                .Property(u => u.DailyLimitBWP)
                .HasPrecision(18, 2);

            // Exchange rate must be positive
            modelBuilder.Entity<ExchangeRate>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_ExchangeRates_Rate_Positive",
                    "[Rate] > 0"));

            // Commission must be between 0% and 100%
            modelBuilder.Entity<CommissionRate>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_CommissionRates_Percentage_Range",
                    "[CommissionPercentage] >= 0 AND [CommissionPercentage] <= 100"));

            // Liquidity balance cannot be negative
            modelBuilder.Entity<Liquidity>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Liquidity_Balance_NonNegative",
                    "[AvailableBalance] >= 0"));

            // Liquidity transaction amount must be positive
            modelBuilder.Entity<LiquidityTransaction>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_LiquidityTransactions_Amount_Positive",
                    "[Amount] > 0"));


            // Order financial validation

            modelBuilder.Entity<ExchangeOrder>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Orders_Amounts_Positive",
                    "[AmountSent] > 0 AND [GrossPayout] >= 0 AND [FinalPayout] >= 0"));

            modelBuilder.Entity<ExchangeOrder>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Orders_Commission_Range",
                    "[CommissionPercentage] >= 0 AND [CommissionPercentage] <= 100"));

            modelBuilder.Entity<ExchangeOrder>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Orders_LimitAmount_NonNegative",
                    "[LimitAmountBWP] >= 0"));

            // Valid order statuses

            modelBuilder.Entity<ExchangeOrder>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Orders_Status_Valid",
                    "[Status] IN ('Pending', 'Processing', 'Completed', 'Cancelled', 'Expired')"));

            // One active commission rule per bank and currency

            modelBuilder.Entity<CommissionRate>()
                .HasIndex(c => new { c.BankName, c.Currency })
                .IsUnique()
                .HasFilter("[IsActive] = 1");

            // One active exchange rate per currency pair
            modelBuilder.Entity<ExchangeRate>()
                .HasIndex(r => r.CurrencyPair)
                .IsUnique()
                .HasFilter("[IsActive] = 1");

            // Order field lengths

            modelBuilder.Entity<ExchangeOrder>()
                .Property(o => o.PublicOrderId)
                .HasMaxLength(5);

            modelBuilder.Entity<ExchangeOrder>()
                .Property(o => o.CurrencyPair)
                .HasMaxLength(6);

            modelBuilder.Entity<ExchangeOrder>()
                .Property(o => o.FromCurrency)
                .HasMaxLength(3);

            modelBuilder.Entity<ExchangeOrder>()
                .Property(o => o.ToCurrency)
                .HasMaxLength(3);

            modelBuilder.Entity<ExchangeOrder>()
                .Property(o => o.Status)
                .HasMaxLength(20);

            // Order search indexes

            modelBuilder.Entity<ExchangeOrder>()
                .HasIndex(o => o.UserKey);

            modelBuilder.Entity<ExchangeOrder>()
                .HasIndex(o => o.Status);

            modelBuilder.Entity<ExchangeOrder>()
                .HasIndex(o => o.CreatedAt);

            // Order history search index

            modelBuilder.Entity<OrderStatusHistory>()
                .HasIndex(h => h.OrderKey);

            // Payment proof search index

            modelBuilder.Entity<PaymentProof>()
                .HasIndex(p => p.OrderKey);

            // Identity verification search indexes

            modelBuilder.Entity<IdentityVerification>()
                .HasIndex(v => v.UserKey);

            modelBuilder.Entity<IdentityVerification>()
                .HasIndex(v => v.VerificationStatus);

            // Public order ID must contain exactly five digits

            modelBuilder.Entity<ExchangeOrder>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Orders_PublicOrderId_Format",
                    "[PublicOrderId] NOT LIKE '%[^0-9]%' AND LEN([PublicOrderId]) = 5"));

            // Valid identity verification statuses

            modelBuilder.Entity<IdentityVerification>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_IdentityVerifications_Status_Valid",
                    "[VerificationStatus] IN ('Pending', 'Approved', 'Rejected')"));


            // Valid payment proof review statuses

            modelBuilder.Entity<PaymentProof>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_PaymentProofs_ReviewStatus_Valid",
                    "[ReviewStatus] IN ('Pending', 'Approved', 'Rejected')"));

            // Valid order history statuses

            modelBuilder.Entity<OrderStatusHistory>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_OrderStatusHistory_NewStatus_Valid",
                    "[NewStatus] IN ('Pending', 'Processing', 'Completed', 'Cancelled', 'Expired')"));

            // Valid notification delivery statuses

            modelBuilder.Entity<Notification>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Notifications_DeliveryStatus_Valid",
                    "[DeliveryStatus] IN ('Pending', 'Sent', 'Failed')"));

            // Valid notification channels

            modelBuilder.Entity<Notification>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Notifications_Channel_Valid",
                    "[Channel] IN ('Website', 'Email', 'Telegram')"));

            // Valid liquidity transaction types

            modelBuilder.Entity<LiquidityTransaction>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_LiquidityTransactions_Type_Valid",
                    "[TransactionType] IN ('Manual Add', 'Manual Deduct', 'Reserve', 'Release', 'Payout')"));


            // Exchange rate currency pair validation
            modelBuilder.Entity<ExchangeRate>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_ExchangeRates_CurrencyPair_Valid",
                    "[CurrencyPair] = CONCAT([FromCurrency], [ToCurrency])"));

            // Order currency pair validation
            modelBuilder.Entity<ExchangeOrder>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Orders_CurrencyPair_Valid",
                    "[CurrencyPair] = CONCAT([FromCurrency], [ToCurrency])"));


            // Valid payment methods in order snapshots

            modelBuilder.Entity<OrderRecipientSnapshot>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_OrderRecipientSnapshots_Method_Valid",
                    "[PaymentMethod] IN ('Phone', 'Card', 'Bank Account')"));


            // Valid recipient payment methods

            modelBuilder.Entity<RecipientPaymentMethod>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_RecipientPaymentMethods_Method_Valid",
                    "[PaymentMethod] IN ('Phone', 'Card', 'Bank Account')"));



            // Recipient payment method field lengths

            modelBuilder.Entity<RecipientPaymentMethod>()
                .Property(r => r.RecipientName)
                .HasMaxLength(100);

            modelBuilder.Entity<RecipientPaymentMethod>()
                .Property(r => r.PaymentMethod)
                .HasMaxLength(30);

            modelBuilder.Entity<RecipientPaymentMethod>()
                .Property(r => r.BankName)
                .HasMaxLength(100);

            modelBuilder.Entity<RecipientPaymentMethod>()
                .Property(r => r.PhoneNumber)
                .HasMaxLength(30);

            modelBuilder.Entity<RecipientPaymentMethod>()
                .Property(r => r.CardNumber)
                .HasMaxLength(50);

            modelBuilder.Entity<RecipientPaymentMethod>()
                .Property(r => r.BankAccountNumber)
                .HasMaxLength(50);


            // Commission field lengths

            modelBuilder.Entity<CommissionRate>()
                .Property(c => c.BankName)
                .HasMaxLength(100);

            modelBuilder.Entity<CommissionRate>()
                .Property(c => c.Currency)
                .HasMaxLength(3);

            // Liquidity currency length

            modelBuilder.Entity<Liquidity>()
                .Property(l => l.Currency)
                .HasMaxLength(3);


            // Exchange configuration
            modelBuilder.Entity<ExchangeRate>()
                .HasKey(r => r.RateRecordId);

            modelBuilder.Entity<CommissionRate>()
                .HasKey(c => c.CommissionId);

            // Customer payment methods
            modelBuilder.Entity<RecipientPaymentMethod>()
                .HasKey(r => r.RecipientId);

            // Liquidity
            modelBuilder.Entity<Liquidity>()
                .HasKey(l => l.LiquidityId);

            modelBuilder.Entity<LiquidityTransaction>()
                .HasKey(t => t.TransactionId);

            // Orders
            modelBuilder.Entity<ExchangeOrder>()
                .HasKey(o => o.OrderKey);

            modelBuilder.Entity<OrderRecipientSnapshot>()
                .HasKey(s => s.SnapshotId);

            modelBuilder.Entity<OrderStatusHistory>()
                .HasKey(h => h.HistoryId);

            // Proofs and verification
            modelBuilder.Entity<PaymentProof>()
                .HasKey(p => p.ProofId);

            modelBuilder.Entity<IdentityVerification>()
                .HasKey(v => v.VerificationId);

            modelBuilder.Entity<StoredFile>()
                .HasKey(f => f.StoredFileId);

            // Notifications
            modelBuilder.Entity<NotificationPreference>()
                .HasKey(p => p.PreferenceId);

            modelBuilder.Entity<Notification>()
                .HasKey(n => n.NotificationId);

            // Audit
            modelBuilder.Entity<AuditLog>()
                .HasKey(a => a.AuditLogId);


        }
    }
    }