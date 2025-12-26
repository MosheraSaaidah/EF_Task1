using Microsoft.EntityFrameworkCore;

namespace ConsoleApp1
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<obj.User> Users { get; set; }
        

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=EF_Task1;TrustServerCertificate=True;Trusted_Connection=True;");
        }
    }
}