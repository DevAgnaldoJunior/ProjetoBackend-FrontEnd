
using BancoDigital.DTOs;
using BancoDigital.Models;
using BancoDigital.Repositories;

namespace BancoDigital.Services
{
    public class ClienteService
    {
        private static readonly List<Cliente> Clientes = new();
        private static int ProximoId = 1;
        private static readonly object Bloqueio = new();

        private readonly IClienteRepository _repository;

        public ClienteService(IClienteRepository repository)
        {
            _repository = repository;
        }

        // Operações temporárias em memória

        public List<Cliente> Listar()
        {
            lock (Bloqueio)
            {
                return Clientes.ToList();
            }
        }

        public Cliente? BuscarPorId(int id)
        {
            lock (Bloqueio)
            {
                return Clientes.FirstOrDefault(c => c.IdCliente == id);
            }
        }

        public Cliente Cadastrar(ClienteDTO dto)
        {
            lock (Bloqueio)
            {
                if (Clientes.Any(c => c.Cpf == dto.Cpf))
                    throw new InvalidOperationException(
                        "CPF já cadastrado.");

                var cliente = CriarCliente(dto);
                cliente.IdCliente = ProximoId++;

                Clientes.Add(cliente);
                return cliente;
            }
        }

        public Cliente? Atualizar(int id, ClienteDTO dto)
        {
            lock (Bloqueio)
            {
                var cliente = Clientes.FirstOrDefault(
                    c => c.IdCliente == id);

                if (cliente == null)
                    return null;

                if (Clientes.Any(c =>
                    c.Cpf == dto.Cpf && c.IdCliente != id))
                    throw new InvalidOperationException(
                        "CPF já cadastrado.");

                AtualizarDados(cliente, dto);
                return cliente;
            }
        }

        public bool Excluir(int id)
        {
            lock (Bloqueio)
            {
                var cliente = Clientes.FirstOrDefault(
                    c => c.IdCliente == id);

                if (cliente == null)
                    return false;

                Clientes.Remove(cliente);
                return true;
            }
        }

        // Operações com MySQL via Repository

        public async Task<List<Cliente>> ListarBancoAsync()
        {
            return await _repository.ListarAsync();
        }

        public async Task<Cliente?> BuscarBancoPorIdAsync(int id)
        {
            return await _repository.BuscarPorIdAsync(id);
        }

        public async Task<Cliente> CadastrarBancoAsync(ClienteDTO dto)
        {
            var existente = await _repository
                .BuscarPorCpfAsync(dto.Cpf);

            if (existente != null)
                throw new InvalidOperationException(
                    "CPF já cadastrado.");

            var cliente = CriarCliente(dto);

            return await _repository.CadastrarAsync(cliente);
        }

        public async Task<Cliente?> AtualizarBancoAsync(
            int id, ClienteDTO dto)
        {
            var cliente = await _repository.BuscarPorIdAsync(id);

            if (cliente == null)
                return null;

            var existente = await _repository
                .BuscarPorCpfAsync(dto.Cpf);

            if (existente != null && existente.IdCliente != id)
                throw new InvalidOperationException(
                    "CPF já cadastrado.");

            AtualizarDados(cliente, dto);

            await _repository.AtualizarAsync(cliente);

            return cliente;
        }

        public async Task<bool> ExcluirBancoAsync(int id)
        {
            var cliente = await _repository.BuscarPorIdAsync(id);

            if (cliente == null)
                return false;

            await _repository.ExcluirAsync(cliente);

            return true;
        }

        private static Cliente CriarCliente(ClienteDTO dto)
        {
            return new Cliente
            {
                Nome = dto.Nome,
                Cpf = dto.Cpf,
                Endereco = dto.Endereco,
                DataNascimento = dto.DataNascimento!.Value
            };
        }

        private static void AtualizarDados(
            Cliente cliente, ClienteDTO dto)
        {
            cliente.Nome = dto.Nome;
            cliente.Cpf = dto.Cpf;
            cliente.Endereco = dto.Endereco;
            cliente.DataNascimento = dto.DataNascimento!.Value;
        }
    }
}
