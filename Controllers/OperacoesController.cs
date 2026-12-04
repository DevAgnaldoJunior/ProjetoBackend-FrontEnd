
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BancoDigital.DTOs;
using BancoDigital.Services;

namespace BancoDigital.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OperacoesController : ControllerBase
    {
        private readonly IContaService _contaService;
        private readonly ContaCadastroService _contaCadastroService;
        private readonly TransacaoService _transacaoService;

        private static readonly object BloqueioConta = new();

        public OperacoesController(
            IContaService contaService,
            ContaCadastroService contaCadastroService,
            TransacaoService transacaoService)
        {
            _contaService = contaService;
            _contaCadastroService = contaCadastroService;
            _transacaoService = transacaoService;
        }

        [HttpGet("saldo/{idConta}")]
        public IActionResult ConsultarSaldo(int idConta)
        {
            lock (BloqueioConta)
            {
                var conta = _contaCadastroService.BuscarPorId(idConta);

                if (conta == null)
                    return NotFound("Conta não encontrada.");

                return Ok(new
                {
                    conta.IdConta,
                    conta.Saldo
                });
            }
        }

        [Authorize(Roles = "Editor")]
        [HttpPost("depositar")]
        public IActionResult Depositar([FromBody] OperacaoDTO dto)
        {
            lock (BloqueioConta)
            {
                var conta = _contaCadastroService.BuscarPorId(dto.IdConta);

                if (conta == null)
                    return NotFound("Conta não encontrada.");

                try
                {
                    decimal saldo = _contaService.Depositar(
                        conta, dto.Valor);

                    _transacaoService.Registrar(
                        conta.IdConta,
                        "DEPOSITO",
                        dto.Valor,
                        "Depósito realizado"
                    );

                    return Ok(new { conta.IdConta, Saldo = saldo });
                }
                catch (ArgumentException ex)
                {
                    return BadRequest(ex.Message);
                }
            }
        }

        [Authorize(Roles = "Editor")]
        [HttpPost("sacar")]
        public IActionResult Sacar([FromBody] OperacaoDTO dto)
        {
            lock (BloqueioConta)
            {
                var conta = _contaCadastroService.BuscarPorId(dto.IdConta);

                if (conta == null)
                    return NotFound("Conta não encontrada.");

                try
                {
                    decimal saldo = _contaService.Sacar(
                        conta, dto.Valor);

                    _transacaoService.Registrar(
                        conta.IdConta,
                        "SAQUE",
                        dto.Valor,
                        "Saque realizado"
                    );

                    return Ok(new { conta.IdConta, Saldo = saldo });
                }
                catch (ArgumentException ex)
                {
                    return BadRequest(ex.Message);
                }
                catch (InvalidOperationException ex)
                {
                    return BadRequest(ex.Message);
                }
            }
        }

        [Authorize(Roles = "Editor")]
        [HttpPost("transferir")]
        public IActionResult Transferir([FromBody] TransferenciaDTO dto)
        {
            lock (BloqueioConta)
            {
                var origem = _contaCadastroService
                    .BuscarPorId(dto.IdContaOrigem);

                var destino = _contaCadastroService
                    .BuscarPorId(dto.IdContaDestino);

                if (origem == null || destino == null)
                    return NotFound(
                        "Conta de origem ou destino não encontrada.");

                try
                {
                    _contaService.Transferir(origem, destino, dto.Valor);

                    _transacaoService.Registrar(
                        origem.IdConta,
                        "TRANSFERENCIA",
                        dto.Valor,
                        $"Transferência enviada para conta {destino.IdConta}"
                    );

                    _transacaoService.Registrar(
                        destino.IdConta,
                        "TRANSFERENCIA",
                        dto.Valor,
                        $"Transferência recebida da conta {origem.IdConta}"
                    );

                    return Ok(new
                    {
                        Mensagem = "Transferência realizada com sucesso.",
                        SaldoOrigem = origem.Saldo,
                        SaldoDestino = destino.Saldo
                    });
                }
                catch (ArgumentException ex)
                {
                    return BadRequest(ex.Message);
                }
                catch (InvalidOperationException ex)
                {
                    return BadRequest(ex.Message);
                }
            }
        }

        [HttpGet("extrato/{idConta}")]
        public IActionResult ConsultarExtrato(int idConta)
        {
            lock (BloqueioConta)
            {
                var conta = _contaCadastroService.BuscarPorId(idConta);

                if (conta == null)
                    return NotFound("Conta não encontrada.");

                var transacoes = _transacaoService.ListarPorConta(idConta);

                return Ok(transacoes.Select(t => new
                {
                    t.IdTransacao,
                    t.IdConta,
                    t.TipoTransacao,
                    t.Valor,
                    t.DataTransacao,
                    t.Descricao
                }).ToList());
            }
        }
    }
}
