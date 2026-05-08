using System.ComponentModel.DataAnnotations;

namespace Project_API_ontwikkeling.Models
{
    public class Country
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
    }
}
