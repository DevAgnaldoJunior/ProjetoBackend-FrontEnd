
using System.ComponentModel.DataAnnotations;

namespace BancoDigital.DTOs
{
    public class ContaDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "Cliente inválido.")]
        public int IdCliente { get; set; }

        [Required(ErrorMessage = "O tipo da conta é obrigatório.")]
        [RegularExpression("CORRENTE|POUPANCA|EMPRESARIAL",
            ErrorMessage = "Tipo de conta inválido.")]
        public string TipoConta { get; set; } = string.Empty;

        [Range(0, double.MaxValue,
            ErrorMessage = "O saldo inicial não pode ser negativo.")]
        public decimal SaldoInicial { get; set; }
    }
}
