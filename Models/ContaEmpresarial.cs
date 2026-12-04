
namespace BancoDigital.Models
{
    public class ContaEmpresarial : ContaBancaria
    {
        public decimal LimiteEmprestimo { get; set; } = 10000m;

        public override decimal CalcularTaxaSaque(decimal valor)
        {
            return 0m;
        }
    }
}
