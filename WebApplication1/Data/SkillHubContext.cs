using Microsoft.EntityFrameworkCore;
using SkillHub.Models;

namespace SkillHub.Data
{
    public class SkillHubContext : DbContext
    {
        public SkillHubContext(DbContextOptions<SkillHubContext> options) : base(options)
        {
        }

        public DbSet<UserAccount> UserAccounts { get; set; }
        public DbSet<Listing> Listings { get; set; }
        public DbSet<ServiceRequest> ServiceRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Listing -> UserAccount relationship
            modelBuilder.Entity<Listing>()
                .HasOne<UserAccount>()
                .WithMany()
                .HasForeignKey("OwnerId")
                .OnDelete(DeleteBehavior.Cascade);

            // Configure ServiceRequest -> UserAccount (Requester) relationship
            modelBuilder.Entity<ServiceRequest>()
                .HasOne<UserAccount>()
                .WithMany()
                .HasForeignKey("RequesterId")
                .OnDelete(DeleteBehavior.Cascade);

            // Configure ServiceRequest -> UserAccount (Provider) relationship
            modelBuilder.Entity<ServiceRequest>()
                .HasOne<UserAccount>()
                .WithMany()
                .HasForeignKey("ProviderId")
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
