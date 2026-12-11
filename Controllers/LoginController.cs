using Chapter.WebApi.Contexts;
using Chapter.WebApi.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;

namespace Chapter.WebApi.Controllers
{
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly ChapterContext _context;
        private readonly IConfiguration _config;

        public LoginController(ChapterContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        /// <summary>Autentica o usuário e retorna um token JWT.</summary>
        [HttpPost]
        public IActionResult Login(LoginViewModel login)
        {
            try
            {
                var usuario = _context.Usuarios
                    .FirstOrDefault(u => u.Email == login.Email && u.Senha == login.Senha);

                if (usuario == null)
                    return Unauthorized(new { mensagem = "E-mail ou senha inválidos" });

                var claims = new[]
                {
                    new Claim(JwtRegisteredClaimNames.Email, usuario.Email),
                    new Claim(JwtRegisteredClaimNames.Jti, usuario.Id.ToString())
                };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: _config["Jwt:Issuer"],
                    audience: _config["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.Now.AddMinutes(30),
                    signingCredentials: creds);

                return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });
            }
            catch (Exception ex) { return StatusCode(500, new { erro = ex.Message }); }
        }
    }
}