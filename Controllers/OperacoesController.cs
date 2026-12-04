
using BancoDigital.DTOs;
using BancoDigital.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BancoDigital.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OperacoesController : ControllerBase
    {
        private readonly BancoOperacoesService _operacoes;
        private readonly ContaCadastroService _contas;
        private readonly TransacaoService _transacoes;

        public OperacoesController(
            BancoOperacoesService operacoes,
            ContaCadastroService contas,
            TransacaoService transacoes)
        {
            _operacoes = operacoes;
            _contas = contas;
            _transacoes = transacoes;
        }

        [HttpGet("saldo/{idConta}")]
        public async Task<IActionResult> ConsultarSaldo(int idConta)
        {
            var conta = await _contas
                .BuscarBancoPorIdAsync(idConta);

            if (conta == null)
                return NotFound("Conta não encontrada.");

            return Ok(new
            {
                conta.IdConta,
                conta.Saldo
            });
        }

        [HttpGet("extrato/{idConta}")]
        public async Task<IActionResult> ConsultarExtrato(int idConta)
        {
            var conta = await _contas
                .BuscarBancoPorIdAsync(idConta);

            if (conta == null)
                return NotFound("Conta não encontrada.");

            var transacoes = await _transacoes
                .ListarBancoPorContaAsync(idConta);

            return Ok(transacoes.Select(t => new
            {
                t.IdTransacao,
                t.IdConta,
                t.TipoTransacao,
                t.Valor,
                t.DataTransacao,
                t.Descricao
            }));
        }

        [Authorize(Roles = "Editor")]
        [HttpPost("depositar")]
        public async Task<IActionResult> Depositar(
            [FromBody] OperacaoDTO dto)
        {
            if (dto.Valor <= 0)
                return BadRequest(
                    "O valor deve ser maior que zero.");

            try
            {
                var saldo = await _operacoes
                    .DepositarAsync(dto.IdConta, dto.Valor);

                return Ok(new
                {
                    Mensagem = "Depósito realizado com sucesso.",
                    dto.IdConta,
                    Saldo = saldo
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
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

        [Authorize(Roles = "Editor")]
        [HttpPost("sacar")]
        public async Task<IActionResult> Sacar(
            [FromBody] OperacaoDTO dto)
        {
            if (dto.Valor <= 0)
                return BadRequest(
                    "O valor deve ser maior que zero.");

            try
            {
                var saldo = await _operacoes
                    .SacarAsync(dto.IdConta, dto.Valor);

                return Ok(new
                {
                    Mensagem = "Saque realizado com sucesso.",
                    dto.IdConta,
                    Saldo = saldo
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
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

        [Authorize(Roles = "Editor")]
        [HttpPost("transferir")]
        public async Task<IActionResult> Transferir(
            [FromBody] TransferenciaDTO dto)
        {
            if (dto.IdContaOrigem == dto.IdContaDestino)
                return BadRequest(
                    "As contas de origem e destino devem ser diferentes.");

            if (dto.Valor <= 0)
                return BadRequest(
                    "O valor deve ser maior que zero.");

            try
            {
                var resultado = await _operacoes.TransferirAsync(
                    dto.IdContaOrigem,
                    dto.IdContaDestino,
                    dto.Valor
                );

                return Ok(new
                {
                    Mensagem = "Transferência realizada com sucesso.",
                    resultado.SaldoOrigem,
                    resultado.SaldoDestino
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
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
}
