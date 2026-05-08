using System.ComponentModel.DataAnnotations;

namespace Project_API_ontwikkeling.Models
{
    public class FastfoodChain
    {
        public int Id { get; set; } 

        [Required(ErrorMessage = "The name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "The name must be between 2 and 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "The CityId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "The CityId must be at least 1.")]
        public int CityId { get; set; }
    }
}
