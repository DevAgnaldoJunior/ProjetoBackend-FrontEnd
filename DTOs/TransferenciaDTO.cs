
using System.ComponentModel.DataAnnotations;

namespace BancoDigital.DTOs
{
    public class TransferenciaDTO
    {
        [Range(1, int.MaxValue)]
        public int IdContaOrigem { get; set; }

        [Range(1, int.MaxValue)]
        public int IdContaDestino { get; set; }

        [Range(typeof(decimal), "0.01", "9999999999999.99",
            ParseLimitsInInvariantCulture = true,
            ErrorMessage = "O valor deve ser maior que zero.")]
        public decimal Valor { get; set; }
    }
}
