using System.ComponentModel.DataAnnotations;
using Claims.Api.Enums;

namespace Claims.Api.DTOs
{
    public class UpdateClaimStatusDto
    {
        [Required]
        [EnumDataType(typeof(ClaimStatus))]
        public ClaimStatus? NewStatus { get; set; }

        [Required]
        public string Remarks { get; set; } = string.Empty;
    }
}