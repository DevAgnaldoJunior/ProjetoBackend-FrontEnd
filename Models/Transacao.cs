
namespace BancoDigital.Models
{
    public class Transacao
    {
        public int IdTransacao { get; set; }
        public int IdConta { get; set; }
        public string TipoTransacao { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public DateTime DataTransacao { get; set; }
        public string? Descricao { get; set; }

        public ContaBancaria Conta { get; set; } = null!;
    }
}
