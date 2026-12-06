using EduSpace.API.Models;
using EduSpace.API.Models.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EduSpace.API.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<User>().ToTable("Users");

            builder.Entity<User>()
                .HasOne(u => u.IdentityUser)
                .WithOne(u => u.UserProfile)
                .HasForeignKey<User>(u => u.IdentityUserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<User>()
                .HasIndex(u => u.IdentityUserId)
                .IsUnique();

            builder.Entity<Feedback>()
    .HasOne(f => f.User)
    .WithMany(u => u.Feedbacks)
    .HasForeignKey(f => f.UserId)
    .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<UserSession>()
    .HasOne(s => s.User)
    .WithMany(u => u.Sessions)
    .HasForeignKey(s => s.UserId)
    .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<UserAction>()
    .HasOne(a => a.User)
    .WithMany(u => u.Actions)
    .HasForeignKey(a => a.UserId)
    .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<CartItem>()
    .HasOne(c => c.User)
    .WithMany(u => u.CartItems)
    .HasForeignKey(c => c.UserId)
    .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<CartItem>()
    .HasIndex(c => new { c.UserId, c.CourseId })
    .IsUnique();
        }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Course> Courses { get; set; }

        public DbSet<CourseProperty> CourseProperties { get; set; }

        public DbSet<CourseImage> CourseImages { get; set; }

        public DbSet<Feedback> Feedbacks { get; set; }

        public DbSet<UserSession> UserSessions { get; set; }

        public DbSet<UserAction> UserActions { get; set; }

        public DbSet<CartItem> CartItems { get; set; }

        public DbSet<User> UserProfiles { get; set; }
        public DbSet<CallbackRequest> CallbackRequests { get; set; }
    }


}