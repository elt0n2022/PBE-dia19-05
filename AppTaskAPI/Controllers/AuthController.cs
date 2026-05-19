using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Data.SqlClient;
using Dapper;
using System.ComponentModel.DataAnnotations;

namespace AppTask.API.Controllers // Ajuste para o namespace correto do seu projeto
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase 
    {
        private readonly string _connectionString;
        private readonly IConfiguration _config;

        public AuthController(IConfiguration config) 
        {
            _config = config;
            _connectionString = config.GetConnectionString("DefaultConnection") 
                ?? throw new InvalidOperationException("String de conexão 'DefaultConnection' não foi encontrada.");
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest login) 
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            using var db = new SqlConnection(_connectionString);
            
            // Consulta parametrizada com Dapper para evitar SQL Injection
            var usuario = db.QueryFirstOrDefault<Usuario>(
                "SELECT * FROM Usuarios WHERE Email = @Email AND Senha = @Senha",
                new { Email = login.Email, Senha = login.Senha }
            );

            if (usuario == null) 
                return Unauthorized("E-mail ou senha inválidos.");

            var token = GerarJwtToken(usuario);
            return Ok(new { Token = token, Nome = usuario.Nome });
        }

        private string GerarJwtToken(Usuario usuario) 
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            
            // Recupera a chave secreta e garante que ela possui tamanho adequado para o HmacSha256 (mínimo de 32 caracteres / 256 bits)
            var jwtKey = _config["Jwt:Key"] ?? "Chave_Super_Secreta_E_Longa_Para_O_Jwt_De_Seguranca";
            var key = Encoding.UTF8.GetBytes(jwtKey);
            
            var tokenDescriptor = new SecurityTokenDescriptor 
            {
                Subject = new ClaimsIdentity(new[] { 
                    new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                    new Claim(ClaimTypes.Email, usuario.Email)
                }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }

    public class LoginRequest 
    {
        [Required(ErrorMessage = "O campo Email é obrigatório.")]
        [EmailAddress(ErrorMessage = "Formato de e-mail inválido.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "O campo Senha é obrigatório.")]
        public string Senha { get; set; }
    }
}