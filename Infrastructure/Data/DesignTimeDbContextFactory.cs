using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GameStore.Infrastructure.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<GameStoreDbContext>
    {
        public GameStoreDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<GameStoreDbContext>();

            // Connection string usando Windows Authentication
            optionsBuilder.UseSqlServer(
                "Server=localhost;Database=GameStoreDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true");

            return new GameStoreDbContext(optionsBuilder.Options);
        }
    }
}
