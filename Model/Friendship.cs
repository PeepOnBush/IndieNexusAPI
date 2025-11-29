using System.ComponentModel.DataAnnotations;

namespace IndieNexusAPI.Model
{
    public class Friendship
    {
        [Key]
        public int FriendshipId { get; set; }
        public string UserId1 { get; set; }
        public string UserId2 { get; set; }
        public DateTime Time { get; set; }
    }
}
