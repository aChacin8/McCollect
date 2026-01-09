using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.EnvironmentVariables;

namespace McCollect.Infrastructure.Data
{
    public class McCollectDbFactory : IDesignTimeDbContextFactory<McCollectDb>
    {
        public McCollectDb CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<McCollectDb>();

            optionsBuilder.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")
                ?? "Server=localhost;Database=McCollectDb;Trusted_Connection=True;TrustServerCertificate=True"
            );

            return new McCollectDb(optionsBuilder.Options);
        }
    }
}
