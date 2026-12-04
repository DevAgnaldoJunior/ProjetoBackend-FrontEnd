
using System.ComponentModel.DataAnnotations;

namespace BancoDigital.DTOs
{
    public class OperacaoDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "Conta inválida.")]
        public int IdConta { get; set; }

        [Range(typeof(decimal), "0.01", "9999999999999.99",
            ParseLimitsInInvariantCulture = true,
            ErrorMessage = "O valor deve ser maior que zero.")]
        public decimal Valor { get; set; }
    }
}
