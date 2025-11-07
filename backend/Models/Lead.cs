using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;


namespace backend.Models
{
    public class Lead
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public LeadCategory Category { get; set; }

        public string? Description { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Price cannot be negative.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public LeadStatus Status { get; set; } = LeadStatus.Pending;

        [Required]
        public int CustomerId { get; set; }
        [Required]
        public Customer Customer { get; set; } = default!;
    }
}
