using Microsoft.EntityFrameworkCore;

namespace BACKEND.Models
{
    public class ElgueroContext : DbContext
    {
        public ElgueroContext(DbContextOptions<ElgueroContext> options) 
            : base(options)
        {
        }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Flavor> Flavors { get; set; }
    }
}
