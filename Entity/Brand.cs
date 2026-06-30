using System.ComponentModel.DataAnnotations;

namespace LandingPageWeb_AspNET.Entity
{
    public class Brand
    {
        public int Id { get; set; }
        [Required]
        public string BrandName { get; set; }
        [Required]
        public string BrandDescription { get; set; }
    }
}
