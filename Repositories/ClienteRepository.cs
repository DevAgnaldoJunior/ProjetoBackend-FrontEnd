
using BancoDigital.Data;
using BancoDigital.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoDigital.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly AppDbContext _context;

        public ClienteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Cliente>> ListarAsync()
        {
            return await _context.Clientes.ToListAsync();
        }

        public async Task<Cliente?> BuscarPorIdAsync(int id)
        {
            return await _context.Clientes
                .FirstOrDefaultAsync(c => c.IdCliente == id);
        }

        public async Task<Cliente?> BuscarPorCpfAsync(string cpf)
        {
            return await _context.Clientes
                .FirstOrDefaultAsync(c => c.Cpf == cpf);
        }

        public async Task<Cliente> CadastrarAsync(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();

            return cliente;
        }

        public async Task AtualizarAsync(Cliente cliente)
        {
            _context.Clientes.Update(cliente);
            await _context.SaveChangesAsync();
        }

        public async Task ExcluirAsync(Cliente cliente)
        {
            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
        }
    }
}
