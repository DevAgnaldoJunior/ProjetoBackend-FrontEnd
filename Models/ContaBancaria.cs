
namespace BancoDigital.Models
{
    public abstract class ContaBancaria
    {
        public int IdConta { get; set; }
        public int IdCliente { get; set; }
        public Cliente Titular { get; set; } = null!;
        public decimal Saldo { get; set; }
        public DateTime DataAbertura { get; set; }

        public abstract decimal CalcularTaxaSaque(decimal valor);
    }
}
