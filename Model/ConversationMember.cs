using System.ComponentModel.DataAnnotations;

namespace IndieNexusAPI.Model
{
    public class ConversationMember
    {
        [Key]
        public int ConversationID { get; set; }
        [Key]
        public string? UserId { get; set; }
        public DateTime JoinTime { get; set; }
    }
}
