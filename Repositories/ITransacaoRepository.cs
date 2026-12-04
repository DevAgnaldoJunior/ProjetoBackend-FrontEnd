
using BancoDigital.Models;

namespace BancoDigital.Repositories
{
    public interface ITransacaoRepository
    {
        Task<List<Transacao>> ListarPorContaAsync(int idConta);

        Task<Transacao?> BuscarPorIdAsync(int id);

        Task<Transacao> CadastrarAsync(Transacao transacao);
    }
}
