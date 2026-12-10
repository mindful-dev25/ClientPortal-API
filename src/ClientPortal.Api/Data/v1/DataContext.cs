using ClientPortal_API.DTOs.v1;
using ClientPortal_API.Schemas.v1;
using Microsoft.EntityFrameworkCore;

namespace ClientPortal_API.Data.v1
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {

        }

        // Widget views moved to ClientPortal.Infrastructure (WidgetViewsDbContext).
        public DbSet<Grid.Order> Orders => Set<Grid.Order>();
        public DbSet<Grid.Inventory> Inventory => Set<Grid.Inventory>();
        public DbSet<Grid.Asn> Asns => Set<Grid.Asn>();

        // User Auth
        public DbSet<Auth.OwdUsers> owdUsers => Set<Auth.OwdUsers>();
        public DbSet<Auth.UserRefreshTokens> userRefreshToken { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Auth.OwdUsers>(entity => {
                entity.ToTable("owd_users");
            });
        }
    }
}
