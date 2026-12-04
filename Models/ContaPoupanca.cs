
namespace BancoDigital.Models
{
    public class ContaPoupanca : ContaBancaria
    {
        public decimal TaxaRendimento { get; set; } = 0.005m;

        public override decimal CalcularTaxaSaque(decimal valor)
        {
            return 0m;
        }
    }
}
