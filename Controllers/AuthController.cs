
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BancoDigital.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;

        public AuthController(
            IConfiguration configuration,
            IWebHostEnvironment environment)
        {
            _configuration = configuration;
            _environment = environment;
        }

        [HttpPost("gerar-token")]
        public IActionResult GerarToken()
        {
            if (!_environment.IsDevelopment())
                return NotFound();

            var chave = _configuration["Jwt:Key"];

            if (string.IsNullOrWhiteSpace(chave))
                return StatusCode(500, "Chave JWT não configurada.");

            var chaveSeguranca = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(chave)
            );

            var credenciais = new SigningCredentials(
                chaveSeguranca,
                SecurityAlgorithms.HmacSha256
            );

            var claims = new[]
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    "usuario-desenvolvimento"
                ),
                new Claim(
                    ClaimTypes.Role,
                    "Editor"
                )
            };

            var expiracao = DateTime.UtcNow.AddHours(2);

            var token = new JwtSecurityToken(
                issuer: "BancoDigital",
                audience: "BancoDigitalFrontend",
                claims: claims,
                expires: expiracao,
                signingCredentials: credenciais
            );

            return Ok(new
            {
                Token = new JwtSecurityTokenHandler()
                    .WriteToken(token),
                Expiracao = expiracao,
                Tipo = "Bearer"
            });
        }
    }
}
