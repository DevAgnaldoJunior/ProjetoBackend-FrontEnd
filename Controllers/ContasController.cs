
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BancoDigital.DTOs;
using BancoDigital.Services;

namespace BancoDigital.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContasController : ControllerBase
    {
        private readonly ContaCadastroService _service;

        public ContasController(ContaCadastroService service)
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
            var conta = _service.BuscarPorId(id);

            if (conta == null)
                return NotFound("Conta não encontrada.");

            return Ok(conta);
        }

        [Authorize(Roles = "Editor")]
        [HttpPost]
        public IActionResult Cadastrar([FromBody] ContaDTO dto)
        {
            try
            {
                var conta = _service.Cadastrar(dto);

                return CreatedAtAction(
                    nameof(BuscarPorId),
                    new { id = conta.IdConta },
                    conta
                );
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "Editor")]
        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, [FromBody] ContaDTO dto)
        {
            try
            {
                var conta = _service.Atualizar(id, dto);

                if (conta == null)
                    return NotFound("Conta não encontrada.");

                return Ok(conta);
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
        [HttpDelete("{id}")]
        public IActionResult Excluir(int id)
        {
            try
            {
                if (!_service.Excluir(id))
                    return NotFound("Conta não encontrada.");

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
