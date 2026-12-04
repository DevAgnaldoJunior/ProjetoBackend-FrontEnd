
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BancoDigital.DTOs;
using BancoDigital.Services;

namespace BancoDigital.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly ClienteService _service;

        public ClientesController(ClienteService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Listar()
        {
            return Ok(_service.Listar());
        }

        [HttpGet("{id}")]
        public IActionResult BuscarPorId(int id)
        {
            var cliente = _service.BuscarPorId(id);

            if (cliente == null)
                return NotFound("Cliente não encontrado.");

            return Ok(cliente);
        }

        [Authorize(Roles = "Editor")]
        [HttpPost]
        public IActionResult Cadastrar([FromBody] ClienteDTO dto)
        {
            try
            {
                var cliente = _service.Cadastrar(dto);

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
        public IActionResult Atualizar(int id, [FromBody] ClienteDTO dto)
        {
            try
            {
                var cliente = _service.Atualizar(id, dto);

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
        public IActionResult Excluir(int id)
        {
            if (!_service.Excluir(id))
                return NotFound("Cliente não encontrado.");

            return NoContent();
        }
    }
}
