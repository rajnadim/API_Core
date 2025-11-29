namespace API_Core.DTOs
{
    public class PasswordResetRequestDto
    {
        public string Admin { get; set; } = null!; // or email if you use email
    }
}
