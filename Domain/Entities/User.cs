using System.ComponentModel.DataAnnotations;

namespace WebApplicationLab.Domain.Entities
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public List<Order> Orders { get; set; } = new List<Order>();
    }
}
