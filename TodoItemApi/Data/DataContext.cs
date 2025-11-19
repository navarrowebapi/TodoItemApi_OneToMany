using Microsoft.EntityFrameworkCore;
using TodoItemApi.Models;

namespace TodoItemApi.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions options) : base(options) 
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AlunoCurso>()
                .HasKey(x => new {x.AlunoId, x.CursoId});

            modelBuilder.Entity<AlunoCurso>()
                .HasOne(x => x.Aluno)
                .WithMany(a => a.AlunosCursos)
                .HasForeignKey(x => x.AlunoId);

            modelBuilder.Entity<AlunoCurso>()
                .HasOne(x => x.Curso)
                .WithMany(c  => c.AlunosCursos)
                .HasForeignKey(x => x.CursoId);
        }

        public DbSet<Todo> TodoTable { get; set; }
        public DbSet<Usuario> UsuariosTable { get; set; }
        public DbSet<Aluno> AlunoTable { get; set; }
        public DbSet<Curso> CursoTable { get; set; }
        public DbSet<AlunoCurso> AlunoCursoTable { get; set; }


    }
}
