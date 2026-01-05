using System.ComponentModel.DataAnnotations;

namespace ChambaBowls.Models
{
    public class Holiday
    {
        public int Id { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        public int Year { get; set; }
    }
}
