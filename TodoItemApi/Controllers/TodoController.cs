using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoItemApi.Data;
using TodoItemApi.Models; // ajuste se suas classes estiverem em outro namespace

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

        // GET: api/todo
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var todos = await _context.TodoTable
                .Include(t => t.Usuario) // inclui o usuário vinculado
                .ToListAsync();


            return Ok(todos);
        }

        // GET api/todo/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var todo = await _context.TodoTable
                .Include(t => t.Usuario)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (todo == null)
                return NotFound(new { Message = $"Tarefa com Id={id} não encontrada." });

            return Ok(todo);
        }

        // POST api/todo
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Todo newTodo)
        {
            if (newTodo == null)
                return BadRequest("O corpo da requisição é inválido.");

            // Verifica se o usuário existe
            var usuario = await _context.UsuariosTable.FindAsync(newTodo.UsuarioId);
            if (usuario == null)
                return BadRequest($"Usuário com Id={newTodo.UsuarioId} não encontrado.");

            _context.TodoTable.Add(newTodo);
            await _context.SaveChangesAsync();

            // Retorna a tarefa criada com o usuário incluso
            var createdTodo = await _context.TodoTable
                .Include(t => t.Usuario)
                .FirstOrDefaultAsync(t => t.Id == newTodo.Id);

            return CreatedAtAction(nameof(GetById), new { id = newTodo.Id }, createdTodo);
        }

        // PUT api/todo/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Todo updatedTodo)
        {
            if (updatedTodo == null)
                return BadRequest("O corpo da requisição é inválido.");

            var existing = await _context.TodoTable.FirstOrDefaultAsync(x => x.Id == id);
            if (existing == null)
                return NotFound(new { Message = $"Tarefa com Id={id} não encontrada." });

            // Verifica se o usuário do updatedTodo existe (caso tenha sido alterado)
            var usuario = await _context.UsuariosTable.FindAsync(updatedTodo.UsuarioId);
            if (usuario == null)
                return BadRequest($"Usuário com Id={updatedTodo.UsuarioId} não encontrado.");

            _context.Entry(existing).CurrentValues.SetValues(updatedTodo);
            await _context.SaveChangesAsync();

            var updated = await _context.TodoTable
                .Include(t => t.Usuario)
                .FirstOrDefaultAsync(t => t.Id == id);

            return Ok(new
            {
                Message = "Tarefa atualizada com sucesso.",
                Updated = updated
            });
        }

        // PATCH api/todo/5/complete
        [HttpPatch("{id}/complete")]
        public async Task<IActionResult> PatchMarkAsComplete(int id)
        {
            var todo = await _context.TodoTable.FirstOrDefaultAsync(x => x.Id == id);
            if (todo == null)
                return NotFound(new { Message = $"Tarefa com Id={id} não encontrada." });

            todo.IsComplete = true;
            _context.TodoTable.Update(todo);
            await _context.SaveChangesAsync();

            var updated = await _context.TodoTable
                .Include(t => t.Usuario)
                .FirstOrDefaultAsync(t => t.Id == id);

            return Ok(new
            {
                Message = $"Tarefa '{todo.Name}' marcada como concluída.",
                Updated = updated
            });
        }

        // DELETE api/todo/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var todo = await _context.TodoTable.FirstOrDefaultAsync(x => x.Id == id);
            if (todo == null)
                return NotFound(new { Message = $"Tarefa com Id={id} não encontrada." });

            _context.TodoTable.Remove(todo);
            await _context.SaveChangesAsync();

            return Ok(new { Message = $"Tarefa '{todo.Name}' removida com sucesso." });
        }
    }
}
