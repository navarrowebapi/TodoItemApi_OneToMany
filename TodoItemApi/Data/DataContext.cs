using Microsoft.EntityFrameworkCore;
using TodoItemApi.Models;

namespace TodoItemApi.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions options) : base(options) 
        {
            
        }

        public DbSet<Todo> TodoTable { get; set; }
        public DbSet<Usuario> UsuariosTable { get; set; }

    }
}
