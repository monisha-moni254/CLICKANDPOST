using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace UsersApi.Models
{
    public class UsersDbContext : IdentityDbContext<User>
    {
       public UsersDbContext(DbContextOptions<UsersDbContext> options) : base(options)
        {
        }   
        public DbSet<User> Users { get; set; }
    }
}
