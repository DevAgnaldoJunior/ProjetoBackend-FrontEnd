
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BancoDigital.Data;

namespace BancoDigital.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BancoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BancoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("boas-vindas")]
        public IActionResult BoasVindas()
        {
            return Ok("Bem-vindo ao Banco Digital!");
        }

        [HttpGet("testar-conexao")]
        public async Task<IActionResult> TestarConexao()
        {
            bool conectado = await _context.Database.CanConnectAsync();

            if (!conectado)
            {
                return StatusCode(503, "Falha na conexão com MySQL.");
            }

            return Ok("Conexão com MySQL realizada com sucesso!");
        }
    }
}
