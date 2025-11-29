using System.ComponentModel.DataAnnotations;

namespace IndieNexusAPI.Model
{
    public class Message
    {
        [Key]
        public int MessageID { get; set; }
        [Required]
        public int ConversationID { get; set; }
        [Required]
        public string UserId { get; set; }
        [Required]
        public string Content { get; set; }
        [Required]
        public DateTime Time { get; set; } // TIMESTAMP in SQL
        //public Conversation Conversation { get; set; }
        //public User User { get; set; }
    }
}
