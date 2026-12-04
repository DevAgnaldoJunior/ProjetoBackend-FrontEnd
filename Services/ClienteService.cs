
using BancoDigital.Data;
using BancoDigital.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoDigital.Services
{
    public class ClienteService
    {
        private readonly AppDbContext _context;

        public ClienteService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Cliente>> ListarBancoAsync()
        {
            return await _context.Clientes
                .AsNoTracking()
                .OrderBy(c => c.IdCliente)
                .ToListAsync();
        }

        public async Task<Cliente?> BuscarBancoPorIdAsync(int id)
        {
            return await _context.Clientes
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdCliente == id);
        }

        public async Task<Cliente> CadastrarBancoAsync(
            Cliente cliente)
        {
            if (await _context.Clientes
                .AnyAsync(c => c.Cpf == cliente.Cpf))
            {
                throw new InvalidOperationException(
                    "CPF já cadastrado.");
            }

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();

            return cliente;
        }

        public async Task<bool> AtualizarBancoAsync(
            int id,
            Cliente dados)
        {
            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.IdCliente == id);

            if (cliente == null)
                return false;

            var cpfExistente = await _context.Clientes
                .AnyAsync(c =>
                    c.Cpf == dados.Cpf &&
                    c.IdCliente != id);

            if (cpfExistente)
                throw new InvalidOperationException(
                    "CPF já cadastrado.");

            cliente.Nome = dados.Nome;
            cliente.Cpf = dados.Cpf;
            cliente.Endereco = dados.Endereco;
            cliente.DataNascimento = dados.DataNascimento;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ExcluirBancoAsync(int id)
        {
            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.IdCliente == id);

            if (cliente == null)
                return false;

            var possuiContas = await _context.Contas
                .AnyAsync(c => c.IdCliente == id);

            var possuiEmprestimos = await _context.Emprestimos
                .AnyAsync(e => e.IdCliente == id);

            if (possuiContas || possuiEmprestimos)
                throw new InvalidOperationException(
                    "O cliente possui contas ou empréstimos vinculados.");

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
