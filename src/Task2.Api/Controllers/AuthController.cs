using Microsoft.AspNetCore.Mvc;
using Task2.Dtos.Auth;
using Task2.Services.Auth;

namespace Task2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(IAuthService auth) : ControllerBase
    {
        private readonly IAuthService _auth = auth;

        [HttpPost("register")]
        [ProducesResponseType(typeof(AuthResultDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> Register([FromBody] RegisterDto input)
        {
            var result = await _auth.RegisterAsync(input);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(AuthResultDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> Login([FromBody] LoginDto input)
        {
            var result = await _auth.LoginAsync(input);
            if (!result.Success) return Unauthorized(result);
            return Ok(result);
        }
    }
}
