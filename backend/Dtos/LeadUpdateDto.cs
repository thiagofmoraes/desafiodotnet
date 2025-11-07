using backend.Models;

namespace backend.Dtos
{
    public class LeadUpdateDto
    {
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public LeadStatus? Status { get; set; }
        public LeadCategory? Category { get; set; }
        public int? CustomerId { get; set; }
    }
}