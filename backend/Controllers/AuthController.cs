using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using backend.Services;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password) || string.IsNullOrWhiteSpace(request.Role))
            {
                return BadRequest(new { success = false, message = "Username, password and role are required." });
            }

            try
            {
                var user = await _userService.AuthenticateAsync(request.Username, request.Password);
                if (user == null)
                {
                    return Unauthorized(new { success = false, message = "Invalid Username or Password." });
                }

                if (!string.Equals(user.Role, request.Role, System.StringComparison.OrdinalIgnoreCase))
                {
                    return Unauthorized(new { success = false, message = $"Account role mismatch. This user is not registered as an {request.Role}." });
                }

                return Ok(new { 
                    success = true, 
                    message = "Login Success",
                    username = user.Username,
                    role = user.Role
                });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Server Database Error: " + ex.Message });
            }
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
