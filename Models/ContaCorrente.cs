
namespace BancoDigital.Models
{
    public class ContaCorrente : ContaBancaria
    {
        public decimal TaxaSaque { get; set; } = 2.50m;

        public override decimal CalcularTaxaSaque(decimal valor)
        {
            return TaxaSaque;
        }
    }
}
