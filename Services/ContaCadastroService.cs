
using BancoDigital.DTOs;
using BancoDigital.Models;

namespace BancoDigital.Services
{
    public class ContaCadastroService
    {
        private static readonly List<ContaBancaria> Contas = new();
        private static readonly object Bloqueio = new();
        private static int ProximoId = 1;

        private readonly ClienteService _clienteService;

        public ContaCadastroService(ClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        public List<ContaBancaria> Listar()
        {
            lock (Bloqueio)
            {
                return Contas.ToList();
            }
        }

        public ContaBancaria? BuscarPorId(int id)
        {
            lock (Bloqueio)
            {
                return Contas.FirstOrDefault(c => c.IdConta == id);
            }
        }

        public ContaBancaria Cadastrar(ContaDTO dto)
        {
            lock (Bloqueio)
            {
                var cliente = _clienteService.BuscarPorId(dto.IdCliente);

                if (cliente == null)
                    throw new KeyNotFoundException("Cliente não encontrado.");

                ContaBancaria conta = CriarConta(dto.TipoConta);

                conta.IdConta = ProximoId++;
                conta.IdCliente = cliente.IdCliente;
                conta.Titular = cliente;
                conta.Saldo = dto.SaldoInicial;
                conta.DataAbertura = DateTime.Today;

                Contas.Add(conta);

                return conta;
            }
        }

        public ContaBancaria? Atualizar(int id, ContaDTO dto)
        {
            lock (Bloqueio)
            {
                var contaAtual = Contas.FirstOrDefault(c => c.IdConta == id);

                if (contaAtual == null)
                    return null;

                var cliente = _clienteService.BuscarPorId(dto.IdCliente);

                if (cliente == null)
                    throw new KeyNotFoundException("Cliente não encontrado.");

                if (dto.SaldoInicial != contaAtual.Saldo)
                    throw new InvalidOperationException(
                        "O saldo não pode ser alterado diretamente. Utilize as operações bancárias.");

                ContaBancaria contaAtualizada = CriarConta(dto.TipoConta);

                contaAtualizada.IdConta = contaAtual.IdConta;
                contaAtualizada.IdCliente = cliente.IdCliente;
                contaAtualizada.Titular = cliente;
                contaAtualizada.Saldo = contaAtual.Saldo;
                contaAtualizada.DataAbertura = contaAtual.DataAbertura;

                int indice = Contas.IndexOf(contaAtual);
                Contas[indice] = contaAtualizada;

                return contaAtualizada;
            }
        }

        public bool Excluir(int id)
        {
            lock (Bloqueio)
            {
                var conta = Contas.FirstOrDefault(c => c.IdConta == id);

                if (conta == null)
                    return false;

                if (conta.Saldo != 0)
                    throw new InvalidOperationException(
                        "Não é possível excluir uma conta com saldo diferente de zero.");

                Contas.Remove(conta);

                return true;
            }
        }

        private static ContaBancaria CriarConta(string tipoConta)
        {
            return tipoConta switch
            {
                "CORRENTE" => new ContaCorrente(),
                "POUPANCA" => new ContaPoupanca(),
                "EMPRESARIAL" => new ContaEmpresarial(),
                _ => throw new ArgumentException("Tipo de conta inválido.")
            };
        }
    }
}
