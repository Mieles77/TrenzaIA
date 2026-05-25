using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WhatsReport.Application.Interfaces;
using WhatsReport.Domain.Entities;

namespace TrenzaIA.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioRepository _userRepo;

        public AuthController(IUsuarioRepository userRepo)
        {
            _userRepo = userRepo;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var jwtSecret      = Environment.GetEnvironmentVariable("JWT_SECRET");
            var jwtIssuer      = Environment.GetEnvironmentVariable("JWT_ISSUER")   ?? "trenzaIAApi";
            var jwtAudience    = Environment.GetEnvironmentVariable("JWT_AUDIENCE") ?? "trenzaIAClient";
            var expiresMinutes = int.TryParse(Environment.GetEnvironmentVariable("JWT_EXPIRES_MINUTES"), out var m) ? m : 60;

            if (string.IsNullOrWhiteSpace(jwtSecret))
                return StatusCode(500, new { message = "JWT_SECRET no está configurado en las variables de entorno." });

            User? user = null;

            if (!string.IsNullOrWhiteSpace(request.CorreoElectronico))
                user = await _userRepo.GetByEmailAsync(request.CorreoElectronico);

            if (user is null && !string.IsNullOrWhiteSpace(request.Nombre))
                user = await _userRepo.GetByNameAsync(request.Nombre);

            if (user is null)
                return Unauthorized(new { message = "Credenciales inválidas." });            

            bool passwordValid = BCrypt.Net.BCrypt.Verify(request.Contraseña, user.Contraseña);
            if (!passwordValid)
                return Unauthorized(new { message = "Credenciales inválidas." });

            var key   = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            Claim[] claims =
            [
                new Claim(JwtRegisteredClaimNames.Sub,   user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.CorreoElectronico, user.CorreoElectronico),
                new Claim(JwtRegisteredClaimNames.Jti,   Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Nombre,               user.Name)
            ];

            var token = new JwtSecurityToken(
                issuer:             jwtIssuer,
                audience:           jwtAudience,
                claims:             claims,
                expires:            DateTime.UtcNow.AddMinutes(expiresMinutes),
                signingCredentials: creds
            );

            return Ok(new
            {
                token      = new JwtSecurityTokenHandler().WriteToken(token),
                expires_at = token.ValidTo,
                name       = user.Nombre,
                email      = user.CorreoElectronico
            });
        }


        /// Registra un nuevo usuario. Solo accesible desde el panel de administración (requiere auth).
        [Microsoft.AspNetCore.Authorization.Authorize]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Nombre) ||
                string.IsNullOrWhiteSpace(request.CorreoElectronico) ||
                string.IsNullOrWhiteSpace(request.Contraseña))
                return BadRequest(new { message = "Nombre, email y contraseña son requeridos." });

            var existing = await _userRepo.GetByEmailAsync(request.CorreoElectronico);
            if (existing is not null)
                return Conflict(new { message = "Ya existe un usuario con ese email." });

            var user = new User
            {
                Name         = request.Nombre,
                Email        = request.CorreoElectronico,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Contraseña)
            };

            var created = await _userRepo.CreateAsync(user);
            return CreatedAtAction(nameof(Login), new { }, new { created.Id, created.Name, created.Email, created.IsAdmin, created.IsActive });
        }
    }

    public record LoginRequest(string? Username, string? Email, string Password);
    public record RegisterRequest(string Nombre, string CorreoElectronico, string Contraseña, string? Role, int? ClientId);
}