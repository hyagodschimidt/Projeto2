using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Projeto2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BibliotecaController : ControllerBase
    {
        private static List<Livro> biblioteca = new List<Livro>();

        [HttpPost]

        public IActionResult Criar([FromBody] Livro livro)
        {
            livro.Id = biblioteca.Count > 0 ? biblioteca.Max(i => i.Id) + 1 : 1;
            biblioteca.Add(livro);

            return CreatedAtAction(nameof(ObterPorId), new { id = livro.Id });
        }

        [HttpGet]

        public IActionResult ObterTodos()
        {
            return Ok(biblioteca);
        }

        [HttpGet("{id}")]
        public IActionResult ObterPorId(int id)
        {
            var livro = biblioteca.FirstOrDefault(l => l.Id == id);
            if (livro == null) return NotFound();
            return Ok(livro);
        }

        [HttpPut]

        public IActionResult Atualizar(int id, [FromBody] Livro livroataulizado)

        {
            var livro = biblioteca.FirstOrDefault(l => l.Id == id);
            if (livro == null) return NotFound();

            livro.name = livroataulizado.name;
            livro.autor = livroataulizado.autor;
            livro.gender =  livroataulizado.gender;
            livro.price = livroataulizado.price;
            livro.quantidade = livroataulizado.quantidade;

            return NoContent();

        }

        [HttpDelete]

        public IActionResult Deletar(int id)
        {
            var livro = biblioteca.FirstOrDefault(l => l.Id == id);
            if (livro == null) return NotFound();

            biblioteca.Remove(livro);
            return Ok();
        }
    }
}

