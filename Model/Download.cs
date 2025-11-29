using System.ComponentModel.DataAnnotations;

namespace IndieNexusAPI.Model
{
    public class Download
    {
        [Key]
        public int GameID { get; set; }
        [Key]
        public string UserId { get; set; }
        public DateTime DownloadTime { get; set; }
    }
}
