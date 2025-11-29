using API_Core.DTOs;
using API_Core.Models;

namespace API_Core.BAL
{
    public interface IAuthService
    {
        Task<(string? Token, string? RefreshToken)> LoginAsync(LoginDto dto);
        Task<UserResponseDto> RegisterAsync(RegisterDto dto);
        Task<(string? Token, string? RefreshToken)> RefreshTokenAsync(string refreshToken);
        Task<bool> RevokeRefreshTokenAsync(string refreshToken);
        Task<bool> RequestPasswordResetAsync(PasswordResetRequestDto dto);
        Task<bool> ResetPasswordAsync(PasswordResetDto dto);
    }
}
