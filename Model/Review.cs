using System.ComponentModel.DataAnnotations;

namespace IndieNexusAPI.Model
{
    public class Review
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public int GameID { get; set; }
        public string UserId { get; set; }
        [Required]
        public string? Comment { get; set; }
        [Required]
        public DateTime CommentTime { get; set; }
    }
}
