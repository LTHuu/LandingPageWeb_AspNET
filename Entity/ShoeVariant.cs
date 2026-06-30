using System.ComponentModel.DataAnnotations;

namespace LandingPageWeb_AspNET.Entity
{
    public class ShoeVariant
    {
        public int Id { get; set; }

        public int ShoeId { get; set; }
        public Shoe Shoe { get; set; }

        [Required]
        public string Color { get; set; }

        [Required]
        public string ColorHash { get; set; }

        [Required]
        public int Size { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public double ShoePrice { get; set; }

    }
}
