using AspNetCoreCrudApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AspNetCoreCrudApp.Controllers.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }


        public DbSet<student> students { get; set; } 
    }
}
