namespace API_Core.DTOs
{
    public class PasswordResetDto
    {
        public string Admin { get; set; } = null!;
        public string Token { get; set; } = null!;
        public string NewPassword { get; set; } = null!;
    }
}
