using System.Reflection.Metadata;

namespace TodoItemApi.Models
{
    public class Todo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsComplete { get; set; }

        public int UsuarioId { get; set; } // Foreign key property
        public Usuario Usuario { get; set; } // Reference navigation property
    }
}
