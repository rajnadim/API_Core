using API_Core.BAL;
using API_Core.DAL;
using API_Core.DTOs;
using API_Core.Models;
using BCrypt.Net;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _repo;
    private readonly IConfiguration _config;
    private readonly TimeSpan _refreshTokenTtl = TimeSpan.FromDays(7);
    private readonly TimeSpan _passwordResetTokenTtl = TimeSpan.FromHours(1);

    public AuthService(IAuthRepository repo, IConfiguration config)
    {
        _repo = repo;
        _config = config;
    }
    public async Task<UserResponseDto> RegisterAsync(RegisterDto dto)
    {
        var exist = await _repo.GetByAdmin(dto.Admin);
        if (exist != null)
            throw new ApplicationException("User already exists");

        var user = new User
        {
            Admin = dto.Admin,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = string.IsNullOrWhiteSpace(dto.Role) ? "User" : dto.Role
        };

        var created = await _repo.AddUser(user);

        return new UserResponseDto
        {
            Id = created.Id,
            Admin = created.Admin,
            Role = created.Role
        };
    }
    public async Task<(string? Token, string? RefreshToken)> LoginAsync(LoginDto dto)
    {
        var user = await _repo.GetByAdmin(dto.Admin);
        if (user == null) return (null, null);

        bool isValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
        if (!isValid) return (null, null);

        var token = GenerateJwtToken(user);
        var refresh = GenerateRefreshToken();

        user.RefreshToken = refresh;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.Add(_refreshTokenTtl);
        await _repo.UpdateUser(user);

        return (token, refresh);
    }

    public async Task<(string? Token, string? RefreshToken)> RefreshTokenAsync(string refreshToken)
    {
        var user = await _repo.GetByRefreshToken(refreshToken);
        if (user == null) return (null, null);

        if (user.RefreshTokenExpiryTime == null || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            return (null, null);

        // rotate refresh token
        var newRefresh = GenerateRefreshToken();
        user.RefreshToken = newRefresh;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.Add(_refreshTokenTtl);

        await _repo.UpdateUser(user);

        var token = GenerateJwtToken(user);
        return (token, newRefresh);
    }
    public async Task<bool> RevokeRefreshTokenAsync(string refreshToken)
    {
        var user = await _repo.GetByRefreshToken(refreshToken);
        if (user == null) return false;

        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;
        await _repo.UpdateUser(user);
        return true;
    }
    public async Task<bool> RequestPasswordResetAsync(PasswordResetRequestDto dto)
    {
        var user = await _repo.GetByAdmin(dto.Admin);
        if (user == null) return false;

        var token = GenerateRandomTokenString();
        user.PasswordResetToken = token;
        user.PasswordResetTokenExpiry = DateTime.UtcNow.Add(_passwordResetTokenTtl);
        await _repo.UpdateUser(user);

        // TODO: send token to user's email. For now return true (or log it)
        // Example: send reset link https://yourfrontend/reset-password?token={token}&admin={user.Admin}
        // You can integrate SMTP (MailKit) here.

        // For debugging you could log token or return it via API (not for production).
        return true;
    }
    public async Task<bool> ResetPasswordAsync(PasswordResetDto dto)
    {
        var user = await _repo.GetByAdmin(dto.Admin);
        if (user == null) return false;

        if (user.PasswordResetToken == null || user.PasswordResetTokenExpiry == null) return false;
        if (user.PasswordResetTokenExpiry < DateTime.UtcNow) return false;
        if (user.PasswordResetToken != dto.Token) return false;

        // token valid -> update password and clear reset token
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        user.PasswordResetToken = null;
        user.PasswordResetTokenExpiry = null;

        // also revoke refresh tokens on password change
        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;

        await _repo.UpdateUser(user);
        return true;
    }
    private string GenerateJwtToken(User user)
    {
        var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]!);
        var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Admin),
                new Claim("UserId", user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role ?? "User")
            };

        var jwt = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(double.Parse(_config["Jwt:ExpireHours"] ?? "2")),
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(jwt);
    }

    private string GenerateRefreshToken()
    {
        var randomBytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        return Convert.ToBase64String(randomBytes);
    }

    private string GenerateRandomTokenString()
    {
        var bytes = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        return Convert.ToBase64String(bytes);
    }

}
