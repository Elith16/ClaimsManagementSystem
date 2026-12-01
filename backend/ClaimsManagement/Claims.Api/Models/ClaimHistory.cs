using Claims.Api.Enums;

namespace Claims.Api.Models
{
    public class ClaimHistory
    {
        public int Id { get; set; }
        public int ClaimId { get; set; }
        public ClaimStatus? PreviousStatus { get; set; }
        public ClaimStatus NewStatus { get; set; }
        public int ChangedByUserId { get; set; }
        public string Remarks { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
