using System.ComponentModel.DataAnnotations;

namespace IndieNexusAPI.Model.HTTP
{
    public class UserInfoModel
    {
        public string? DisplayName { get; set; } = null;
        public string? PhoneNumber { get; set; } = null;
        public DateOnly? DayOfBirth { get; set; } = null;
        public IFormFile? Avatar { get; set; } = null;
        public string? FacebookUrl { get; set; }
        public string? GithubUrl { get; set; }
    }
}
