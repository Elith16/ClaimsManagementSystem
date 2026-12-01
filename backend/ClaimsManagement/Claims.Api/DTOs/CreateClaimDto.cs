using System.ComponentModel.DataAnnotations;

namespace Claims.Api.DTOs
{
    public class CreateClaimDto
    {
        [Required]
        public string ClaimType { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime? IncidentDate { get; set; }

        [Range(typeof(decimal), "0.01", "79228162514264337593543950335")]
        public decimal ClaimAmount { get; set; }

        [Required]
        [StringLength(3, MinimumLength = 3)]
        public string Currency { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int ClaimantId { get; set; }
    }
}