namespace Claims.Api.DTOs
{
    public class ClaimResponseDto
    {
        public int Id { get; set; }
        public string ClaimNumber { get; set; } = string.Empty;
        public string ClaimType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime IncidentDate { get; set; }
        public decimal ClaimAmount { get; set; }
        public decimal? SettlementAmount { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int ClaimantId { get; set; }
        public string ClaimantName { get; set; } = string.Empty;
        public int? AssignedOfficerId { get; set; }
        public string? AssignedOfficerName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}