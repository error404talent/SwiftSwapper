
using GameStore.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace GameStore.API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Database tables
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductProperty> ProductProperties => Set<ProductProperty>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Manufacturer> Manufacturers => Set<Manufacturer>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Feedback> Feedback => Set<Feedback>();
    public DbSet<UserSession> UserSessions => Set<UserSession>();
    public DbSet<UserAction> UserActions => Set<UserAction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Unique constraints
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Product>()
            .HasIndex(p => p.Alias)
            .IsUnique();

        modelBuilder.Entity<Category>()
            .HasIndex(c => c.Alias)
            .IsUnique();

        modelBuilder.Entity<UserSession>()
            .HasIndex(s => s.SessionToken)
            .IsUnique();

        // Product - Category
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Product - Manufacturer
        modelBuilder.Entity<Product>()
            .HasOne<Manufacturer>()
            .WithMany(m => m.Products)
            .HasForeignKey(p => p.ManufacturerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Product - Properties
        modelBuilder.Entity<ProductProperty>()
            .HasOne(pp => pp.Product)
            .WithMany(p => p.Properties)
            .HasForeignKey(pp => pp.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // Product - Images
        modelBuilder.Entity<ProductImage>()
            .HasOne(pi => pi.Product)
            .WithMany(p => p.Images)
            .HasForeignKey(pi => pi.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // User - Feedback
        modelBuilder.Entity<Feedback>()
            .HasOne(f => f.User)
            .WithMany(u => u.Feedbacks)
            .HasForeignKey(f => f.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // User - Sessions
        modelBuilder.Entity<UserSession>()
            .HasOne(s => s.User)
            .WithMany(u => u.Sessions)
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // User - Actions
        modelBuilder.Entity<UserAction>()
            .HasOne(a => a.User)
            .WithMany(u => u.Actions)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Decimal precision
        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ProductProperty>()
            .Property(p => p.PropertyPrice)
            .HasPrecision(18, 2);
    }
}
