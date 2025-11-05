using Microsoft.EntityFrameworkCore;

namespace livrariaAPIs.Models
{
    public class ToDoContext : DbContext
    {
        public ToDoContext(DbContextOptions<ToDoContext> options)
            : base(options)
        {
        }

        public DbSet<Produto> todoProducts { get; set; }
    }
}