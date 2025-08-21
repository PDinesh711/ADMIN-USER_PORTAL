using Microsoft.EntityFrameworkCore;
using WebApplication3.Models;

namespace WebApplication3.Database
{
    public class DatabaseDbContext: DbContext
    {
        public DatabaseDbContext(DbContextOptions options) :base(options)
        {
            
        }

        //DbSet 
        public DbSet<Admin> admins { get; set; }
        public DbSet<User> users { get; set; }
    }
}
