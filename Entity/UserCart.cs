using System.ComponentModel.DataAnnotations.Schema;

namespace LandingPageWeb_AspNET.Entity
{
    public class UserCart
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public int ShoeVarId { get; set; }
        public ShoeVariant ShoeVariant { get; set; }

        public int Quantity { get; set; }

        [NotMapped] // Không lưu xuống DB, tính toán theo thời gian thực
        public double TotalPrice => Quantity * ShoeVariant.ShoePrice;
    }
}
