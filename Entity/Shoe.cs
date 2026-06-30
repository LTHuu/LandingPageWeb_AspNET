using System.ComponentModel.DataAnnotations;

namespace LandingPageWeb_AspNET.Entity
{
    public class Shoe
    {
        public int Id { get; set; }

        [Required]
        public string ShoeName { get; set; }

        public int BrandId { get; set; }
        public Brand brand { get; set; }

        [Required]
        public string Description { get; set; }

        public ICollection<ShoeVariant> Shoes { get; set; } = new List<ShoeVariant>();
    }
}
