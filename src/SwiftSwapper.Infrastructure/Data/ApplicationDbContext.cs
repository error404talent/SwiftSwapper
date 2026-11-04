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