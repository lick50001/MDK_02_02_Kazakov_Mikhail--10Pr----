using System.Collections.Generic;

namespace APIGigaChat.Models
{
    public class Request
    {
        public string model { get; set; } = string.Empty;
        public List<Message> messages { get; set; } = new();
        public bool stream { get; set; }
        public int repetition_penalty { get; set; }

        public class Message
        {
            public string role { get; set; } = string.Empty;
            public string content { get; set; } = string.Empty;
        }
    }
}
