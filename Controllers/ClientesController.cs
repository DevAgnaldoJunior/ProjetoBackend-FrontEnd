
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
    public class ClientesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ClientesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var clientes = await _context.Clientes
                .AsNoTracking()
                .ToListAsync();

            return Ok(clientes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> BuscarPorId(int id)
        {
            var cliente = await _context.Clientes
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdCliente == id);

            if (cliente == null)
                return NotFound("Cliente não encontrado.");

            return Ok(cliente);
        }

        [Authorize(Roles = "Editor")]
        [HttpPost]
        public async Task<IActionResult> Cadastrar(
            [FromBody] ClienteDTO dto)
        {
            if (!dto.DataNascimento.HasValue)
                return BadRequest(
                    "A data de nascimento é obrigatória.");

            if (dto.DataNascimento.Value.Date > DateTime.Today)
                return BadRequest(
                    "A data de nascimento não pode ser futura.");

            var cpfExistente = await _context.Clientes
                .AnyAsync(c => c.Cpf == dto.Cpf);

            if (cpfExistente)
                return Conflict("CPF já cadastrado.");

            var cliente = new Cliente
            {
                Nome = dto.Nome,
                Cpf = dto.Cpf,
                Endereco = dto.Endereco,
                DataNascimento = dto.DataNascimento.Value
            };

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(BuscarPorId),
                new { id = cliente.IdCliente },
                cliente
            );
        }

        [Authorize(Roles = "Editor")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(
            int id,
            [FromBody] ClienteDTO dto)
        {
            if (!dto.DataNascimento.HasValue)
                return BadRequest(
                    "A data de nascimento é obrigatória.");

            if (dto.DataNascimento.Value.Date > DateTime.Today)
                return BadRequest(
                    "A data de nascimento não pode ser futura.");

            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.IdCliente == id);

            if (cliente == null)
                return NotFound("Cliente não encontrado.");

            var cpfExistente = await _context.Clientes
                .AnyAsync(c => c.Cpf == dto.Cpf &&
                               c.IdCliente != id);

            if (cpfExistente)
                return Conflict("CPF já cadastrado.");

            cliente.Nome = dto.Nome;
            cliente.Cpf = dto.Cpf;
            cliente.Endereco = dto.Endereco;
            cliente.DataNascimento = dto.DataNascimento.Value;

            await _context.SaveChangesAsync();

            return Ok(cliente);
        }

        [Authorize(Roles = "Editor")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Excluir(int id)
        {
            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.IdCliente == id);

            if (cliente == null)
                return NotFound("Cliente não encontrado.");

            var possuiContas = await _context.Contas
                .AnyAsync(c => c.IdCliente == id);

            if (possuiContas)
                return Conflict(
                    "Não é possível excluir um cliente que possui contas."
                );

            var possuiEmprestimos = await _context.Emprestimos
                .AnyAsync(e => e.IdCliente == id);

            if (possuiEmprestimos)
                return Conflict(
                    "Não é possível excluir um cliente que possui empréstimos."
                );

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
