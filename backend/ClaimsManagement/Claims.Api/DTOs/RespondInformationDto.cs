using System.ComponentModel.DataAnnotations;

namespace Claims.Api.DTOs
{
    public class RespondInformationDto
    {
        [Required]
        public string ResponseMessage { get; set; } = string.Empty;
    }
}