
using System.ComponentModel.DataAnnotations;

namespace BancoDigital.DTOs
{
    public class TransacaoDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "Conta inválida.")]
        public int IdConta { get; set; }

        [Required(ErrorMessage = "O tipo da transação é obrigatório.")]
        [RegularExpression("DEPOSITO|SAQUE",
            ErrorMessage = "Tipo de transação inválido.")]
        public string TipoTransacao { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "9999999999999.99",
            ParseLimitsInInvariantCulture = true,
            ErrorMessage = "O valor deve ser maior que zero.")]
        public decimal Valor { get; set; }

        public string? Descricao { get; set; }
    }
}
