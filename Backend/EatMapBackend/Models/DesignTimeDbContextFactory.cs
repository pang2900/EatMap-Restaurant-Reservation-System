using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace EatMapBackend.Models
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<EatMapV2Context>
    {
        public EatMapV2Context CreateDbContext(string[] args)
        {
                        IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .AddJsonFile($"appsettings.Development.json", optional: true)
                .Build();

            var builder = new DbContextOptionsBuilder<EatMapV2Context>();
            var connectionString = configuration.GetConnectionString("EatMapV2");

            builder.UseSqlServer(connectionString);

            return new EatMapV2Context(builder.Options);
        }
    }
}
