
using BancoDigital.Models;

namespace BancoDigital.Repositories
{
    public interface IContaRepository
    {
        Task<List<ContaBancaria>> ListarAsync();

        Task<ContaBancaria?> BuscarPorIdAsync(int id);

        Task<List<ContaBancaria>> BuscarPorClienteAsync(int idCliente);

        Task<ContaBancaria> CadastrarAsync(ContaBancaria conta);

        Task AtualizarAsync(ContaBancaria conta);

        Task ExcluirAsync(ContaBancaria conta);
    }
}
