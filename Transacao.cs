namespace ControleGastos.Models
{
    public class Transacao //Entidade Transacao
    {
        public int Id { get; set; }
        public string Descricao { get; set; }
        public decimal Valor { get; set; }
        public string Tipo { get; set; } // "Despesa" ou "Receita"
        public int PessoaId { get; set; }
        public Pessoa Pessoa { get; set; }
    }
}
