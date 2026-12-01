using Claims.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Claims.Api.Data
{
    public class ClaimsDbContext : DbContext
    {
        public ClaimsDbContext(
            DbContextOptions<ClaimsDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Claim> Claims { get; set; }
        public DbSet<ClaimHistory> ClaimHistories { get; set; }
        public DbSet<InformationRequest> InformationRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Claim and claimant relationship
            modelBuilder.Entity<Claim>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(c => c.ClaimantId)
                .OnDelete(DeleteBehavior.Restrict);

            // Claim and assigned officer relationship
            modelBuilder.Entity<Claim>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(c => c.AssignedOfficerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Claim history and claim relationship
            modelBuilder.Entity<ClaimHistory>()
                .HasOne<Claim>()
                .WithMany()
                .HasForeignKey(h => h.ClaimId)
                .OnDelete(DeleteBehavior.Restrict);

            // Claim history and user relationship
            modelBuilder.Entity<ClaimHistory>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(h => h.ChangedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Information request and claim relationship
            modelBuilder.Entity<InformationRequest>()
                .HasOne<Claim>()
                .WithMany()
                .HasForeignKey(r => r.ClaimId)
                .OnDelete(DeleteBehavior.Restrict);

            // Information request and requesting user relationship
            modelBuilder.Entity<InformationRequest>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(r => r.RequestedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
