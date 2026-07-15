using Microsoft.AspNetCore.Mvc;
using ControleGastos.Data;
using ControleGastos.Models;

namespace ControleGastos.Controllers
{
    // Define que esta classe é um Controller de API.
    // O atributo [ApiController] ativa recursos automáticos como validação de parâmetros.
    [ApiController]

    // Define a rota base do controller.
    // "api/[controller]" significa que o nome da classe (sem o sufixo "Controller") será usado como parte da URL.
    [Route("api/[controller]")]
    public class TransacoesController : ControllerBase
    {
        // Cria uma variável privada para armazenar o contexto do banco de dados.
        private readonly AppDbContext _context;

        // Construtor que recebe o contexto via injeção de dependência.
        // Isso permite acessar o banco de dados dentro dos métodos do controller.
        public TransacoesController(AppDbContext context)
        {
            _context = context;
        }

        // Método GET: retorna todas as transações cadastradas no banco.
        [HttpGet]
        public IActionResult GetTransacoes()
        {
            var transacoes = _context.Transacoes.ToList();
            return Ok(transacoes); // Retorna o resultado com status HTTP 200 (OK).
        }

        // Método POST: cria uma nova transação.
        [HttpPost]
        public IActionResult CriarTransacao(Transacao transacao)
        {
            _context.Transacoes.Add(transacao); // Adiciona a transação ao contexto.
            _context.SaveChanges(); // Salva as alterações no banco.
            return CreatedAtAction(nameof(GetTransacoes), new { id = transacao.Id }, transacao); // Retorna status 201 (Created) e o objeto criado.
        }

        // Método DELETE: remove uma transação pelo ID.
        [HttpDelete("{id}")]
        public IActionResult DeletarTransacao(int id)
        {
            var transacao = _context.Transacoes.Find(id); // Busca a transação pelo ID.
            if (transacao == null) return NotFound(); // Retorna 404 se não encontrar.

            _context.Transacoes.Remove(transacao); // Remove do contexto.
            _context.SaveChanges(); // Aplica a exclusão no banco.
            return NoContent(); // Retorna status 204 (sem conteúdo).
        }
    }
}
