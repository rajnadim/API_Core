using API_Core.BAL;
using API_Core.DTOs;
using API_Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Core.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;

        public AuthController(IAuthService authService)
        {
            _auth = authService;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var user = await _auth.RegisterAsync(dto);
            return CreatedAtAction(nameof(Register), new { id = user.Id }, user);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var (token, refresh) = await _auth.LoginAsync(dto);
            if (token == null) return Unauthorized(new { message = "Invalid username or password" });

            return Ok(new { token, refreshToken = refresh });
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequestDto dto)
        {
            var (token, refresh) = await _auth.RefreshTokenAsync(dto.RefreshToken);
            if (token == null) return Unauthorized(new { message = "Invalid or expired refresh token" });
            return Ok(new { token, refreshToken = refresh });
        }

        [Authorize]
        [HttpPost("revoke-refresh")]
        public async Task<IActionResult> Revoke([FromBody] RefreshRequestDto dto)
        {
            var ok = await _auth.RevokeRefreshTokenAsync(dto.RefreshToken);
            if (!ok) return NotFound();
            return NoContent();
        }

        [HttpPost("request-password-reset")]
        public async Task<IActionResult> RequestPasswordReset([FromBody] PasswordResetRequestDto dto)
        {
            var ok = await _auth.RequestPasswordResetAsync(dto);
            if (!ok) return NotFound(new { message = "User not found" });

            return Ok(new { message = "Password reset requested. Check configured email (or log) for token." });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] PasswordResetDto dto)
        {
            var ok = await _auth.ResetPasswordAsync(dto);
            if (!ok) return BadRequest(new { message = "Invalid token or token expired" });

            return Ok(new { message = "Password has been reset successfully" });
        }

        // Example of role-protected endpoint
        [Authorize(Roles = "Admin")]
        [HttpGet("admin-only")]
        public IActionResult AdminOnly()
        {
            return Ok(new { message = "Hello Admin!" });
        }

    }
}
