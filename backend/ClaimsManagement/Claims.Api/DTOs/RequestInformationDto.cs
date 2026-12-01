using System.ComponentModel.DataAnnotations;

namespace Claims.Api.DTOs
{
    public class RequestInformationDto
    {
        [Required]
        public string RequestMessage { get; set; } = string.Empty;
    }
}