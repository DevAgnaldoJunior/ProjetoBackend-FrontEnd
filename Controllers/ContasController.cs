
using BancoDigital.Data;
using BancoDigital.DTOs;
using BancoDigital.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BancoDigital.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ContasController(AppDbContext context)
        {
            _context = context;
        }

        private static object ResumoConta(ContaBancaria conta)
        {
            return new
            {
                conta.IdConta,
                conta.IdCliente,
                TipoConta = conta switch
                {
                    ContaCorrente => "CORRENTE",
                    ContaPoupanca => "POUPANCA",
                    ContaEmpresarial => "EMPRESARIAL",
                    _ => "DESCONHECIDO"
                },
                conta.Saldo,
                conta.DataAbertura
            };
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var contas = await _context.Contas
                .AsNoTracking()
                .OrderBy(c => c.IdConta)
                .ToListAsync();

            return Ok(contas.Select(ResumoConta));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> BuscarPorId(int id)
        {
            var conta = await _context.Contas
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdConta == id);

            if (conta == null)
                return NotFound("Conta não encontrada.");

            return Ok(ResumoConta(conta));
        }

        [Authorize(Roles = "Editor")]
        [HttpPost]
        public async Task<IActionResult> Cadastrar(
            [FromBody] ContaDTO dto)
        {
            var clienteExiste = await _context.Clientes
                .AnyAsync(c => c.IdCliente == dto.IdCliente);

            if (!clienteExiste)
                return BadRequest("Cliente não encontrado.");

            var tipo = dto.TipoConta?.Trim().ToUpperInvariant();

            if (tipo != "CORRENTE" &&
                tipo != "POUPANCA" &&
                tipo != "EMPRESARIAL")
            {
                return BadRequest(
                    "Tipo de conta inválido. Use CORRENTE, POUPANCA ou EMPRESARIAL."
                );
            }

            if (dto.SaldoInicial < 0)
                return BadRequest(
                    "O saldo inicial não pode ser negativo.");

            ContaBancaria conta = tipo switch
            {
                "CORRENTE" => new ContaCorrente(),
                "POUPANCA" => new ContaPoupanca(),
                "EMPRESARIAL" => new ContaEmpresarial(),
                _ => throw new InvalidOperationException()
            };

            conta.IdCliente = dto.IdCliente;
            conta.Saldo = dto.SaldoInicial;
            conta.DataAbertura = DateTime.Today;

            _context.Contas.Add(conta);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(BuscarPorId),
                new { id = conta.IdConta },
                ResumoConta(conta)
            );
        }

        [Authorize(Roles = "Editor")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(
            int id,
            [FromBody] ContaDTO dto)
        {
            var conta = await _context.Contas
                .FirstOrDefaultAsync(c => c.IdConta == id);

            if (conta == null)
                return NotFound("Conta não encontrada.");

            var clienteExiste = await _context.Clientes
                .AnyAsync(c => c.IdCliente == dto.IdCliente);

            if (!clienteExiste)
                return BadRequest("Cliente não encontrado.");

            var tipoAtual = conta switch
            {
                ContaCorrente => "CORRENTE",
                ContaPoupanca => "POUPANCA",
                ContaEmpresarial => "EMPRESARIAL",
                _ => "DESCONHECIDO"
            };

            var tipoSolicitado = dto.TipoConta?
                .Trim()
                .ToUpperInvariant();

            if (tipoSolicitado != tipoAtual)
            {
                return BadRequest(
                    "Não é permitido alterar o tipo de uma conta existente."
                );
            }

            // O saldo não é alterado pelo CRUD.
            // Depósitos, saques e transferências possuem rotas próprias.
            conta.IdCliente = dto.IdCliente;

            await _context.SaveChangesAsync();

            return Ok(ResumoConta(conta));
        }

        [Authorize(Roles = "Editor")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Excluir(int id)
        {
            var conta = await _context.Contas
                .FirstOrDefaultAsync(c => c.IdConta == id);

            if (conta == null)
                return NotFound("Conta não encontrada.");

            if (conta.Saldo != 0)
                return Conflict(
                    "Não é possível excluir uma conta com saldo diferente de zero."
                );

            var possuiTransacoes = await _context.Transacoes
                .AnyAsync(t => t.IdConta == id);

            if (possuiTransacoes)
                return Conflict(
                    "Não é possível excluir uma conta com histórico de transações."
                );

            var possuiCartoes = await _context.Cartoes
                .AnyAsync(c => c.IdConta == id);

            if (possuiCartoes)
                return Conflict(
                    "Não é possível excluir uma conta que possui cartões."
                );

            _context.Contas.Remove(conta);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
