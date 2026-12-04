
namespace BancoDigital.Models
{
    public class Emprestimo
    {
        public int IdEmprestimo { get; set; }
        public int IdCliente { get; set; }
        public decimal ValorSolicitado { get; set; }
        public decimal TaxaJurosMensal { get; set; }
        public int QuantidadeParcelas { get; set; }
        public DateTime DataSolicitacao { get; set; }
        public string StatusEmprestimo { get; set; } = "SOLICITADO";

        public Cliente Cliente { get; set; } = null!;
    }
}
