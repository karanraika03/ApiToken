using ApiToken.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiToken.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private static List<UserLogin> _users = new();
        private readonly JwtService _jwtService;

        public AuthController(JwtService jwtService)
        {
            _jwtService = jwtService;
        }
        [HttpPost("register")]
        public IActionResult Register(UserLogin user)
        {
            if (_users.Any(x => x.UserName == user.UserName))
                return BadRequest("User already exists");

            _users.Add(user);
            return Ok("User registered successfully");
        }
        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var user = _users.FirstOrDefault(x => x.UserName == dto.UserName && x.Password == dto.Password);
            if (user == null)
                return Unauthorized("Invalid username or password");

            var token = _jwtService.GenerateToken(user);
            return Ok(new { Token = token });
        }
        [HttpGet("test")]
        [Microsoft.AspNetCore.Authorization.Authorize]
        public IActionResult Test()
        {
            return Ok("You are authorized");
        }
    }
}
