using System.Collections.Generic;

namespace APIGigaChat.Models.Response
{
    public class ResponseMessage
    {
        public List<Choice> choices { get; set; } = new();
        public int created { get; set; }
        public string model { get; set; } = string.Empty;
        public string @object { get; set; } = string.Empty;
        public Usage usage { get; set; } = new();

        public class Usage
        {
            public int completion_tokens { get; set; }
            public int prompt_tokens { get; set; }
            public int system_tokens { get; set; }
            public int total_tokens { get; set; }
        }

        public class Choice
        {
            public string finish_reason { get; set; } = string.Empty;
            public int index { get; set; }
            public Request.Message message { get; set; } = new();
        }
    }
}
