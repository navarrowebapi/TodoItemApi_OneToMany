using Microsoft.AspNetCore.Mvc;
using TodoItemApi.Data;

namespace TodoItemApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        private readonly DataContext _context;

        public TodoController(DataContext context)
        {
            _context = context;
        }

        // GET: api/<TodoController>
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_context.TodoTable.ToList()); //SELECT *...
        }

        // GET api/<TodoController>/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var todo = _context.TodoTable.FirstOrDefault(x => x.Id == id);
            if (todo == null)
            {
                //return NotFound();
                return NotFound(new { Message = $"Tarefa com Id={id} não encontrada." });
            }
            return Ok(todo);
        }

        // POST api/todo
        [HttpPost]
        public IActionResult Post([FromBody] Todo newTodo)
        {
            if (newTodo == null)
                return BadRequest("O corpo da requisição é inválido.");

            if (_context.TodoTable.Any(x => x.Id == newTodo.Id))
                return Conflict(new { Message = $"Já existe uma tarefa com Id={newTodo.Id}." });

            

            _context.TodoTable.Add(newTodo);
            _context.SaveChanges();

            return CreatedAtAction(nameof(Get), new { id = newTodo.Id }, newTodo);
        }

        // PUT api/todo/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Todo updatedTodo)
        {
            if (updatedTodo == null)
                return BadRequest("O corpo da requisição é inválido.");

            var existing = _context.TodoTable.FirstOrDefault(x => x.Id == id);
            if (existing == null)
                return NotFound(new { Message = $"Tarefa com Id={id} não encontrada." });

            _context.Entry(existing).CurrentValues.SetValues(updatedTodo);
            _context.SaveChanges();

            return Ok(new
            {
                Message = "Tarefa atualizada com sucesso.",
                Updated = existing
            });
        }

        // PATCH api/todo/5/complete
        [HttpPatch("{id}/complete")]
        public IActionResult PatchMarkAsComplete(int id)
        {
            Todo? todo = BuscarTodo(id);
            if (todo == null)
                return NotFound(new { Message = $"Tarefa com Id={id} não encontrada." });

            todo.IsComplete = true;
            _context.Entry(todo).CurrentValues.SetValues(todo);
            _context.SaveChanges();

            return Ok(new
            {
                Message = $"Tarefa '{todo.Name}' marcada como concluída.",
                Updated = todo
            });
        }

        private Todo? BuscarTodo(int id)
        {
            return _context.TodoTable.FirstOrDefault(x => x.Id == id);
        }

        // DELETE api/todo/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var todo = _context.TodoTable.FirstOrDefault(x => x.Id == id);
            if (todo == null)
                return NotFound(new { Message = $"Tarefa com Id={id} não encontrada." });

            _context.TodoTable.Remove(todo);
            _context.SaveChanges();
            return Ok(new { Message = $"Tarefa '{todo.Name}' removida com sucesso." });
        }
    }
}
