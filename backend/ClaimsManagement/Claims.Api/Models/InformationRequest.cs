namespace Claims.Api.Models
{
    public class InformationRequest
    {
        public int Id { get; set; }
        public int ClaimId { get; set; }
        public int RequestedByUserId { get; set; }
        public string RequestMessage { get; set; } = string.Empty;
        public string? ResponseMessage { get; set; }
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
        public DateTime? RespondedAt { get; set; }
        public bool IsResolved { get; set; } = false;
    }
}
