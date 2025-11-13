namespace TodoItemApi.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }

        public List<Todo> AFazeres { get; set; } // Collection navigation property
    }
}
