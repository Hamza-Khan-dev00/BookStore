using Microsoft.EntityFrameworkCore;

namespace BookStore.Models
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
        {
         
        }
        public DbSet<Entity.Books> Books {  get; set; }
        public DbSet<Entity.author> Authors { get; set; }
        public DbSet<Entity.useraccount> User { get; set; }

    }
}
