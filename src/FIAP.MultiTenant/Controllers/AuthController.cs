using FIAP.MultiTenantMultiDatabase.API.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace FIAP.MultiTenant.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (request.Username == "cliente1" || request.Username == "cliente2")
            {
                var secretKey = _configuration["Jwt:SecretKey"]!;
                var issuer = _configuration["Jwt:Issuer"]!;
                var audience = _configuration["Jwt:Audience"]!;
                var clienteId = request.Username == "cliente1" ? "1" : "2";

                var token = JwtHelper.GerarJwt(secretKey, issuer, audience, request.Username, clienteId);

                return Ok(new { token });
            }

            return Unauthorized();
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
