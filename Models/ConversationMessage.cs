namespace AliceAI
{
    public class ConversationMessage
    {
        public MessageType Type { get; set; }
        public string Content { get; set; } = string.Empty;
        public System.DateTime Timestamp { get; set; }
    }

    public enum MessageType
    {
        User,
        Assistant
    }
}
