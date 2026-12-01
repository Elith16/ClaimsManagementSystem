using Claims.Api.Enums;

namespace Claims.Api.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.Claimant;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
