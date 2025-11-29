using System.ComponentModel.DataAnnotations;

namespace IndieNexusAPI.Model.HTTP
{
    public class PostCommentModel
    {
        [Required]
        public int GameId { get; set; }
        [Required]
        public string Comment { get; set; }
    }
}
