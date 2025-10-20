using Microsoft.AspNetCore.Mvc;
using FlutterAuthAPI.Models;
using FlutterAuthAPI.Services;

namespace FlutterAuthAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserService _userService;

        public AuthController(UserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User user)
        {
            var existing = await _userService.GetByEmailAsync(user.Email);
            if (existing != null)
                return BadRequest("Email already registered");

            await _userService.CreateAsync(user);
            return Ok(new { message = "Register success" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] User user)
        {
            var existing = await _userService.GetByEmailAsync(user.Email);
            if (existing == null || existing.Password != user.Password)
                return Unauthorized("Invalid email or password");

            return Ok(new { message = "Login success", name = existing.Name });
        }
    }
}
