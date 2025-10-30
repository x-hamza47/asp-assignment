using crud_practice.Models;
using Microsoft.EntityFrameworkCore;

namespace crud_practice.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

       public DbSet<Product> Products { get; set; }
    }
}
