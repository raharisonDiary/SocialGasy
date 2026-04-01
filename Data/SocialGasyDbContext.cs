using Microsoft.EntityFrameworkCore;
using SocialGasy.Models;

namespace SocialGasy.Data
{
    public class SocialGasyDbContext : DbContext
    {
        public SocialGasyDbContext(DbContextOptions<SocialGasyDbContext> options) 
            : base(options)
        {
        }

        public DbSet<Citizen> Citizens { get; set; }
        public DbSet<Campaign> Campaigns { get; set; }
        public DbSet<Distribution> Distributions { get; set; }
        public DbSet<OtpCode> OtpCodes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Citizen>()
                .HasIndex(c => c.CIN)
                .IsUnique();
        }
    }
}