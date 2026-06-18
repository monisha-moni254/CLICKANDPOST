
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
namespace FeedsApi.Models
{
    public class FeedsDbContext:DbContext
    {

        public FeedsDbContext(DbContextOptions<FeedsDbContext> options) : base(options)
        {
        }

        public DbSet<Feed> Feeds { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
    }
}
