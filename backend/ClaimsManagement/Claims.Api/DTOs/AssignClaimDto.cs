using System.ComponentModel.DataAnnotations;

namespace Claims.Api.DTOs
{
    public class AssignClaimDto
    {
        [Range(1, int.MaxValue)]
        public int AssignedOfficerId { get; set; }
    }
}