
using BancoDigital.Models;
using BancoDigital.Repositories;

namespace BancoDigital.Services
{
    public class TransacaoService
    {
        private readonly ITransacaoRepository _repository;

        public TransacaoService(ITransacaoRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Transacao>> ListarBancoPorContaAsync(
            int idConta)
        {
            return await _repository.ListarPorContaAsync(idConta);
        }

        public async Task<Transacao?> BuscarBancoPorIdAsync(int id)
        {
            return await _repository.BuscarPorIdAsync(id);
        }

        public async Task<Transacao> RegistrarBancoAsync(
            int idConta,
            string tipoTransacao,
            decimal valor,
            string? descricao = null)
        {
            if (valor <= 0)
                throw new ArgumentException(
                    "O valor deve ser maior que zero.");

            var tiposPermitidos = new[]
            {
                "DEPOSITO",
                "SAQUE",
                "TRANSFERENCIA"
            };

            var tipo = tipoTransacao.Trim().ToUpperInvariant();

            if (!tiposPermitidos.Contains(tipo))
                throw new ArgumentException(
                    "Tipo de transação inválido.");

            var transacao = new Transacao
            {
                IdConta = idConta,
                TipoTransacao = tipo,
                Valor = valor,
                DataTransacao = DateTime.Now,
                Descricao = descricao
            };

            return await _repository.CadastrarAsync(transacao);
        }
    }
}
