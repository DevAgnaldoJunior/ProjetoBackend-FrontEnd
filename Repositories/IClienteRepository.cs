
using BancoDigital.Models;

namespace BancoDigital.Repositories
{
    public interface IClienteRepository
    {
        Task<List<Cliente>> ListarAsync();

        Task<Cliente?> BuscarPorIdAsync(int id);

        Task<Cliente?> BuscarPorCpfAsync(string cpf);

        Task<Cliente> CadastrarAsync(Cliente cliente);

        Task AtualizarAsync(Cliente cliente);

        Task ExcluirAsync(Cliente cliente);
    }
}
