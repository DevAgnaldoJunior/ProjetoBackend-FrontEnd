
using BancoDigital.Data;
using BancoDigital.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoDigital.Repositories
{
    public class TransacaoRepository : ITransacaoRepository
    {
        private readonly AppDbContext _context;

        public TransacaoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Transacao>> ListarPorContaAsync(
            int idConta)
        {
            return await _context.Transacoes
                .AsNoTracking()
                .Where(t => t.IdConta == idConta)
                .OrderByDescending(t => t.DataTransacao)
                .ToListAsync();
        }

        public async Task<Transacao?> BuscarPorIdAsync(int id)
        {
            return await _context.Transacoes
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.IdTransacao == id);
        }

        public async Task<Transacao> CadastrarAsync(
            Transacao transacao)
        {
            _context.Transacoes.Add(transacao);

            await _context.SaveChangesAsync();

            return transacao;
        }
    }
}
