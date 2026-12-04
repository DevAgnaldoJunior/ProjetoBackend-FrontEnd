
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BancoDigital.DTOs;
using BancoDigital.Services;

namespace BancoDigital.Controllers
{
    [ApiController]
    [Route("api/clientes-banco")]
    public class ClientesBancoController : ControllerBase
    {
        private readonly ClienteService _service;

        public ClientesBancoController(ClienteService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var clientes = await _service.ListarBancoAsync();
            return Ok(clientes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> BuscarPorId(int id)
        {
            var cliente = await _service.BuscarBancoPorIdAsync(id);

            if (cliente == null)
                return NotFound("Cliente não encontrado.");

            return Ok(cliente);
        }

        [Authorize(Roles = "Editor")]
        [HttpPost]
        public async Task<IActionResult> Cadastrar(
            [FromBody] ClienteDTO dto)
        {
            try
            {
                var cliente = await _service.CadastrarBancoAsync(dto);

                return CreatedAtAction(
                    nameof(BuscarPorId),
                    new { id = cliente.IdCliente },
                    cliente
                );
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [Authorize(Roles = "Editor")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(
            int id, [FromBody] ClienteDTO dto)
        {
            try
            {
                var cliente = await _service.AtualizarBancoAsync(id, dto);

                if (cliente == null)
                    return NotFound("Cliente não encontrado.");

                return Ok(cliente);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [Authorize(Roles = "Editor")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Excluir(int id)
        {
            if (!await _service.ExcluirBancoAsync(id))
                return NotFound("Cliente não encontrado.");

            return NoContent();
        }
    }
}
