
using BancoDigital.Models;

namespace BancoDigital.Services
{
    public class ContaService : IContaService
    {
        public decimal Depositar(ContaBancaria conta, decimal valor)
        {
            if (valor <= 0)
                throw new ArgumentException(
                    "O valor do depósito deve ser maior que zero.");

            conta.Saldo += valor;

            return conta.Saldo;
        }

        public decimal Sacar(ContaBancaria conta, decimal valor)
        {
            if (valor <= 0)
                throw new ArgumentException(
                    "O valor do saque deve ser maior que zero.");

            decimal taxa = conta.CalcularTaxaSaque(valor);
            decimal valorTotal = valor + taxa;

            if (conta.Saldo < valorTotal)
                throw new InvalidOperationException(
                    "Saldo insuficiente para realizar o saque.");

            conta.Saldo -= valorTotal;

            return conta.Saldo;
        }

        public void Transferir(
            ContaBancaria origem,
            ContaBancaria destino,
            decimal valor)
        {
            if (valor <= 0)
                throw new ArgumentException(
                    "O valor da transferência deve ser maior que zero.");

            if (origem.IdConta == destino.IdConta)
                throw new ArgumentException(
                    "As contas de origem e destino devem ser diferentes.");

            if (origem.Saldo < valor)
                throw new InvalidOperationException(
                    "Saldo insuficiente para realizar a transferência.");

            origem.Saldo -= valor;
            destino.Saldo += valor;
        }
    }
}
