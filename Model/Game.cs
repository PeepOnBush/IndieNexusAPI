using System.ComponentModel.DataAnnotations;

namespace IndieNexusAPI.Model
{
    public class Game
    {
        [Key]
        public int GameID { get; set; }
        public string? UserId { get; set; }
        [Required]
        [MaxLength(100)]
        public string GameName { get; set; }
        [MaxLength(100)]
        public string Developer { get; set; }
        public string Description { get; set; }
        [MaxLength(20)]
        public string Version { get; set; }
        [MaxLength(255)]
        public string ImageURL { get; set; }
        public DateTime TimeUpload { get; set; }
        public bool IsApprove { get; set; } = false;
        public DateOnly DateApprove { get; set; }
    }
}
