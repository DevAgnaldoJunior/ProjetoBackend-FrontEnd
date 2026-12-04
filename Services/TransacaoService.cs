
using BancoDigital.Models;

namespace BancoDigital.Services
{
    public class TransacaoService
    {
        private readonly List<Transacao> _transacoes = new();
        private readonly object _bloqueio = new();
        private int _proximoId = 1;

        public Transacao Registrar(
            int idConta,
            string tipoTransacao,
            decimal valor,
            string? descricao = null)
        {
            lock (_bloqueio)
            {
                var transacao = new Transacao
                {
                    IdTransacao = _proximoId++,
                    IdConta = idConta,
                    TipoTransacao = tipoTransacao,
                    Valor = valor,
                    DataTransacao = DateTime.Now,
                    Descricao = descricao
                };

                _transacoes.Add(transacao);

                return transacao;
            }
        }

        public List<Transacao> ListarPorConta(int idConta)
        {
            lock (_bloqueio)
            {
                return _transacoes
                    .Where(t => t.IdConta == idConta)
                    .OrderByDescending(t => t.DataTransacao)
                    .ToList();
            }
        }
    }
}
