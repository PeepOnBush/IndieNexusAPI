using System.ComponentModel.DataAnnotations;

namespace IndieNexusAPI.Model
{
    public class Conversation
    {
        [Key]
        public int ConversationID { get; set; }
        [MaxLength(255)]
        public string? ConversationName { get; set; }
        public bool IsGroup { get; set; } = false;
        public DateTime CreationTime { get; set; }
    }
}
