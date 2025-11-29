using System.ComponentModel.DataAnnotations;

namespace IndieNexusAPI.Model.HTTP
{
    public class LoginModel
    {
        [Required]
        public string Username { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
    }

}
