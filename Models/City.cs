using System.ComponentModel.DataAnnotations;

namespace Project_API_ontwikkeling.Models
{
    public class City
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int CountryId { get; set; }
    }
}
