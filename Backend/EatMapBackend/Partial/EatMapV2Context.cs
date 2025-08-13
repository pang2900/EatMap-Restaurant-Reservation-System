using Microsoft.EntityFrameworkCore;

namespace EatMapBackend.Models
{
    public partial class EatMapV2Context : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                IConfiguration Config = new ConfigurationBuilder()
                    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                    .AddJsonFile("appsetting.json")
                    .Build();
                optionsBuilder.UseSqlServer(Config.GetConnectionString("EatMapV2"));
            }
        }
    }
}
