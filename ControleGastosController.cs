using Microsoft.AspNetCore.Mvc;
using ControleGastos.Models;
using ControleGastos.Data;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ControleGastosController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ControleGastosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetPessoas()
        {
            var pessoas = _context.Pessoas.ToList();
            return Ok(pessoas);
        }

        [HttpPost]
        public IActionResult CriarPessoa(Pessoa pessoa)
        {
            _context.Pessoas.Add(pessoa);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetPessoas), new { id = pessoa.Id }, pessoa);
        }

        [HttpDelete("{id}")]
        public IActionResult DeletarPessoa(int id)
        {
            var pessoa = _context.Pessoas.Find(id);
            if (pessoa == null) return NotFound();

            _context.Pessoas.Remove(pessoa);
            _context.SaveChanges();
            return NoContent();
        }
    }
}