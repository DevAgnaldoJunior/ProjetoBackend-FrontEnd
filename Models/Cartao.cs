
namespace BancoDigital.Models
{
    public class Cartao
    {
        public int IdCartao { get; set; }
        public int IdConta { get; set; }
        public string Numero { get; set; } = string.Empty;
        public int Via { get; set; } = 1;
        public string StatusCartao { get; set; } = "ATIVO";
        public decimal Limite { get; set; }

        public ContaBancaria Conta { get; set; } = null!;
    }
}
