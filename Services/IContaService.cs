
using BancoDigital.Models;

namespace BancoDigital.Services
{
    public interface IContaService
    {
        decimal Depositar(ContaBancaria conta, decimal valor);

        decimal Sacar(ContaBancaria conta, decimal valor);

        void Transferir(
            ContaBancaria origem,
            ContaBancaria destino,
            decimal valor);
    }
}
