using APIPets.Models;
using Microsoft.EntityFrameworkCore;

namespace APIPets.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    
         public DbSet<User> User { get; set; }
        public DbSet<Pets> Pet { get; set; }
    }
}
