namespace API_Core.DTOs
{
    public class VendorDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Image { get; set; } = null!;
        public Boolean Status { get; set; } 
        public string url { get; set; } = null!;
        public Boolean vendor { get; set; }
        public string short_descriptions { get; set; } = null!;
        public string long_descriptions { get; set; } = null!;
        public string title { get; set; } = null!;
        public string description { get; set; } = null!;
        public string h1 { get; set; } = null!;
    }
}
