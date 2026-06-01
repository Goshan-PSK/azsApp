using Microsoft.EntityFrameworkCore;
using Azs.Shared;

namespace Azs.Server.Data
{
    public class AzsDbContext : DbContext
    {
        public DbSet<Tank> Tanks { get; set; }
        public DbSet<Pump> Pumps { get; set; }
        public DbSet<LoyaltyCard> LoyaltyCards { get; set; }
        public DbSet<FuelDelivery> FuelDeliveries { get; set; }
        public DbSet<WorkShift> WorkShifts { get; set; }
        public DbSet<Sale> Sales { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=luk;Username=postgres;Password=0000");
        }
    }
}
