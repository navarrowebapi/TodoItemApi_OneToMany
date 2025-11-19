
namespace TodoItemApi.Models
{
    public class Aluno
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<AlunoCurso> AlunosCursos { get; set; }
    }
}
