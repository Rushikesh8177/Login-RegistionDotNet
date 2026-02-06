using Microsoft.EntityFrameworkCore;


namespace Login_Registion.Models
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options)
        {

        }
        
        public DbSet<User> Users { get; set; }

    }
}
