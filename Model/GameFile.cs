using System.ComponentModel.DataAnnotations;

namespace IndieNexusAPI.Model
{
    public class GameFile
    {
        [Key]
        public int ID { get; set; }
        public int GameID { get; set; }
        [Required]
        [MaxLength(255)]
        public string FileURL { get; set; }
        public int FileSize { get; set; }
        //public Game Game { get; set; }
    }
}
