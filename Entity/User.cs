using System.ComponentModel.DataAnnotations;

namespace LandingPageWeb_AspNET.Entity
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string UserName { get; set; }

        [Required, EmailAddress, MaxLength(50)]
        public string Email { get; set; }

        [Required, MinLength(8), MaxLength(50)]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; }

        public DateTime DateTime { get; set; } = DateTime.Now;

    }
}
