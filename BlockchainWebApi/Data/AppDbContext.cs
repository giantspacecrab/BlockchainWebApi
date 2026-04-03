using BlockchainWebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BlockchainWebApi.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<BlockchainData> BlockchainData { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
    }
}
