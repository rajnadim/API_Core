namespace API_Core.DTOs
{
    public class UserResponseDto
    {
        public int Id { get; set; }
        public string Admin { get; set; } = null!;
        public string Role { get; set; } = null!;
    }
}
