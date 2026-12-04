
using BancoDigital.Data;
using BancoDigital.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoDigital.Services
{
    public class BancoOperacoesService
    {
        private readonly AppDbContext _context;

        private const decimal SaldoMaximo =
            9999999999999.99m;

        public BancoOperacoesService(AppDbContext context)
        {
            _context = context;
        }

        private static void ValidarValor(decimal valor)
        {
            if (valor <= 0)
                throw new ArgumentException(
                    "O valor deve ser maior que zero.");

            if (decimal.Round(valor, 2) != valor)
                throw new ArgumentException(
                    "O valor deve ter no máximo duas casas decimais.");

            if (valor > SaldoMaximo)
                throw new ArgumentException(
                    "O valor excede o limite permitido.");
        }

        private static void ValidarSaldo(decimal saldo)
        {
            if (saldo < 0)
                throw new InvalidOperationException(
                    "Saldo insuficiente.");

            if (saldo > SaldoMaximo)
                throw new InvalidOperationException(
                    "O saldo excede o limite permitido.");
        }

        // Bloqueia a linha no MySQL até o término
        // da transação, evitando movimentações simultâneas.
        private async Task<ContaBancaria> BloquearContaAsync(
            int idConta)
        {
            var contas = await _context.Contas
                .FromSqlInterpolated(
                    $"SELECT * FROM contas WHERE id_conta = {idConta} FOR UPDATE"
                )
                .ToListAsync();

            var conta = contas.FirstOrDefault();

            if (conta == null)
                throw new KeyNotFoundException(
                    $"Conta {idConta} não encontrada.");

            return conta;
        }

        public async Task<decimal> DepositarAsync(
            int idConta,
            decimal valor)
        {
            ValidarValor(valor);

            await using var transacaoBanco =
                await _context.Database.BeginTransactionAsync();

            var conta = await BloquearContaAsync(idConta);

            ValidarSaldo(conta.Saldo + valor);

            conta.Saldo += valor;

            _context.Transacoes.Add(new Transacao
            {
                IdConta = idConta,
                TipoTransacao = "DEPOSITO",
                Valor = valor,
                DataTransacao = DateTime.Now,
                Descricao = "Depósito realizado"
            });

            await _context.SaveChangesAsync();
            await transacaoBanco.CommitAsync();

            return conta.Saldo;
        }

        public async Task<decimal> SacarAsync(
            int idConta,
            decimal valor)
        {
            ValidarValor(valor);

            await using var transacaoBanco =
                await _context.Database.BeginTransactionAsync();

            var conta = await BloquearContaAsync(idConta);

            decimal taxa = conta.CalcularTaxaSaque(valor);

            if (taxa < 0)
                throw new InvalidOperationException(
                    "A taxa de saque é inválida.");

            decimal valorTotal = valor + taxa;

            if (conta.Saldo < valorTotal)
                throw new InvalidOperationException(
                    "Saldo insuficiente para o saque e a taxa.");

            conta.Saldo -= valorTotal;

            _context.Transacoes.Add(new Transacao
            {
                IdConta = idConta,
                TipoTransacao = "SAQUE",
                Valor = valor,
                DataTransacao = DateTime.Now,
                Descricao = taxa > 0
                    ? $"Saque realizado. Taxa: R$ {taxa:F2}"
                    : "Saque realizado"
            });

            await _context.SaveChangesAsync();
            await transacaoBanco.CommitAsync();

            return conta.Saldo;
        }

        public async Task<(decimal SaldoOrigem,
            decimal SaldoDestino)> TransferirAsync(
            int idContaOrigem,
            int idContaDestino,
            decimal valor)
        {
            ValidarValor(valor);

            if (idContaOrigem == idContaDestino)
                throw new ArgumentException(
                    "As contas devem ser diferentes.");

            await using var transacaoBanco =
                await _context.Database.BeginTransactionAsync();

            // Ordem fixa para reduzir o risco de deadlock.
            int primeiroId = Math.Min(
                idContaOrigem, idContaDestino);

            int segundoId = Math.Max(
                idContaOrigem, idContaDestino);

            var primeiraConta =
                await BloquearContaAsync(primeiroId);

            var segundaConta =
                await BloquearContaAsync(segundoId);

            var origem = primeiraConta.IdConta == idContaOrigem
                ? primeiraConta
                : segundaConta;

            var destino = primeiraConta.IdConta == idContaDestino
                ? primeiraConta
                : segundaConta;

            if (origem.Saldo < valor)
                throw new InvalidOperationException(
                    "Saldo insuficiente para transferência.");

            ValidarSaldo(destino.Saldo + valor);

            origem.Saldo -= valor;
            destino.Saldo += valor;

            var data = DateTime.Now;

            _context.Transacoes.Add(new Transacao
            {
                IdConta = origem.IdConta,
                TipoTransacao = "TRANSFERENCIA",
                Valor = valor,
                DataTransacao = data,
                Descricao =
                    $"Transferência enviada para conta {destino.IdConta}"
            });

            _context.Transacoes.Add(new Transacao
            {
                IdConta = destino.IdConta,
                TipoTransacao = "TRANSFERENCIA",
                Valor = valor,
                DataTransacao = data,
                Descricao =
                    $"Transferência recebida da conta {origem.IdConta}"
            });

            await _context.SaveChangesAsync();
            await transacaoBanco.CommitAsync();

            return (origem.Saldo, destino.Saldo);
        }
    }
}
