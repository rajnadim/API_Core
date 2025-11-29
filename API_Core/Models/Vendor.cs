using System.ComponentModel.DataAnnotations.Schema;

namespace API_Core.Models
{
    [Table("tbl_vendors")]
    public class Vendor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public Boolean Status { get; set; }
        public string url { get; set; }
        public Boolean vendor { get; set; }
        public string short_descriptions { get; set; }
        public string long_descriptions { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public string h1 { get; set; }
    }
}
