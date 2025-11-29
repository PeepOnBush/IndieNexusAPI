using System.ComponentModel.DataAnnotations;

namespace IndieNexusAPI.Model.HTTP
{
    public class GameUploadModel
    {
        [Required]
        public required string GameName { get; set; }
        [Required]
        public required IFormFile GameFile { get; set; }
        [Required]
        public required string GameVersion { get; set; }
        public string Developer {  get; set; }
        public string Description { get; set; }
        public IFormFile Image { get; set; }
        public List<string> Category { get; set; } = new List<string>();
    }
}
