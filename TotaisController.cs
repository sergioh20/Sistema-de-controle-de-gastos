using Microsoft.AspNetCore.Mvc;
using ControleGastos.Models;
using ControleGastos.Data;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TotaisController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TotaisController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetTotais()
        {
            var pessoas = await _context.Pessoas.Include(p => p.Transacoes).ToListAsync();

            var resultado = pessoas.Select(p => new
            {
                Pessoa = p.Nome,
                Receitas = p.Transacoes.Where(t => t.Tipo == "Receita").Sum(t => t.Valor),
                Despesas = p.Transacoes.Where(t => t.Tipo == "Despesa").Sum(t => t.Valor),
                Saldo = p.Transacoes.Where(t => t.Tipo == "Receita").Sum(t => t.Valor) -
                        p.Transacoes.Where(t => t.Tipo == "Despesa").Sum(t => t.Valor)
            }).ToList();

            var totalGeral = new
            {
                Receitas = resultado.Sum(r => r.Receitas),
                Despesas = resultado.Sum(r => r.Despesas),
                Saldo = resultado.Sum(r => r.Saldo)
            };

            return Ok(new { Pessoas = resultado, TotalGeral = totalGeral });
        }
    }
}