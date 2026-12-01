using Claims.Api.Enums;

namespace Claims.Api.Models
{
    public class Claim
    {
        public int Id { get; set; }
        public string ClaimNumber { get; set; } = string.Empty;
        public string ClaimType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime IncidentDate { get; set; }
        public decimal ClaimAmount { get; set; }
        public decimal? SettlementAmount { get; set; }
        public string Currency { get; set; } = string.Empty;
        public ClaimStatus Status { get; set; } = ClaimStatus.Submitted;
        public int ClaimantId { get; set; }
        public int? AssignedOfficerId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
