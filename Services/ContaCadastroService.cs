
using BancoDigital.Data;
using BancoDigital.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoDigital.Services
{
    public class ContaCadastroService
    {
        private readonly AppDbContext _context;

        public ContaCadastroService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ContaBancaria>> ListarBancoAsync()
        {
            return await _context.Contas
                .AsNoTracking()
                .OrderBy(c => c.IdConta)
                .ToListAsync();
        }

        public async Task<ContaBancaria?> BuscarBancoPorIdAsync(
            int id)
        {
            return await _context.Contas
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdConta == id);
        }

        public async Task<ContaBancaria> CadastrarBancoAsync(
            ContaBancaria conta)
        {
            var clienteExiste = await _context.Clientes
                .AnyAsync(c => c.IdCliente == conta.IdCliente);

            if (!clienteExiste)
                throw new KeyNotFoundException(
                    "Cliente não encontrado.");

            if (conta.Saldo < 0)
                throw new ArgumentException(
                    "O saldo não pode ser negativo.");

            conta.DataAbertura = DateTime.Today;

            _context.Contas.Add(conta);
            await _context.SaveChangesAsync();

            return conta;
        }

        public async Task<bool> AtualizarBancoAsync(
            int id,
            int idCliente)
        {
            var conta = await _context.Contas
                .FirstOrDefaultAsync(c => c.IdConta == id);

            if (conta == null)
                return false;

            var clienteExiste = await _context.Clientes
                .AnyAsync(c => c.IdCliente == idCliente);

            if (!clienteExiste)
                throw new KeyNotFoundException(
                    "Cliente não encontrado.");

            conta.IdCliente = idCliente;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ExcluirBancoAsync(int id)
        {
            var conta = await _context.Contas
                .FirstOrDefaultAsync(c => c.IdConta == id);

            if (conta == null)
                return false;

            if (conta.Saldo != 0)
                throw new InvalidOperationException(
                    "Não é possível excluir uma conta com saldo.");

            var possuiTransacoes = await _context.Transacoes
                .AnyAsync(t => t.IdConta == id);

            var possuiCartoes = await _context.Cartoes
                .AnyAsync(c => c.IdConta == id);

            if (possuiTransacoes || possuiCartoes)
                throw new InvalidOperationException(
                    "A conta possui transações ou cartões vinculados.");

            _context.Contas.Remove(conta);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
