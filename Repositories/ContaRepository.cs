
using BancoDigital.Data;
using BancoDigital.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoDigital.Repositories
{
    public class ContaRepository : IContaRepository
    {
        private readonly AppDbContext _context;

        public ContaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ContaBancaria>> ListarAsync()
        {
            return await _context.Contas
                .Include(c => c.Titular)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<ContaBancaria?> BuscarPorIdAsync(int id)
        {
            return await _context.Contas
                .Include(c => c.Titular)
                .FirstOrDefaultAsync(c => c.IdConta == id);
        }

        public async Task<List<ContaBancaria>> BuscarPorClienteAsync(
            int idCliente)
        {
            return await _context.Contas
                .Include(c => c.Titular)
                .AsNoTracking()
                .Where(c => c.IdCliente == idCliente)
                .ToListAsync();
        }

        public async Task<ContaBancaria> CadastrarAsync(
            ContaBancaria conta)
        {
            _context.Contas.Add(conta);

            await _context.SaveChangesAsync();

            return conta;
        }

        public async Task AtualizarAsync(ContaBancaria conta)
        {
            _context.Contas.Update(conta);

            await _context.SaveChangesAsync();
        }

        public async Task ExcluirAsync(ContaBancaria conta)
        {
            _context.Contas.Remove(conta);

            await _context.SaveChangesAsync();
        }
    }
}
