using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // para FirstOrDefaultAsync
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UsuariosAPI.Data;

namespace UsuariosAPI.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly UsuariosDbContext _context;

        public AuthController(IConfiguration configuration, UsuariosDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            // Busca usuario (si tuvieras contraseña, aquí la validarías también)
            var user = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == request.Email); // <--- ajustado

            if (user == null) return Unauthorized();

            // claims para el JWT
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),  // <--- ajustado
                new Claim(ClaimTypes.Role, user.Rol)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new { token = tokenString });
        }
    }

    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty; // <--- ajustado
        // public string Password { get; set; } // si manejas contraseñas
    }
}
