using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace IndieNexusAPI.Model
{
    public class User : IdentityUser
    {
        public string? DisplayName { get; set; }
        public DateOnly? DateOfBirth { get; set; } = DateOnly.MinValue;
        public bool? IsBanned { get; set; } = false;
        public string? AvatarUrl { get; set; }
        public string? FacebookUrl { get; set; }
        public string? GithubUrl { get; set; }
        public string? QRCodeUrl { get; set; }
    }
}
