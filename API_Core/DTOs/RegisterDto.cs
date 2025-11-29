namespace API_Core.DTOs
{
    public class RegisterDto
    {
        public string Admin { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string? Role { get; set; } = "User";
    }
}
