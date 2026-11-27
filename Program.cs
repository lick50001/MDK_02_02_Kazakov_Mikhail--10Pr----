using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using APIGigaChat.Models;
using APIGigaChat.Models.Response;

namespace APIGigaChat
{
    internal class Program
    {
        static string ClientId = "01a23770-7a6a-7b60-9c20-c7dfb9e9b841";
        static string AuthorizationKey = "MDFhMjM3NzAtN2E2YS03YjYwLTljMjAtYzdkZmI5ZTliODQxOjk5NWY0NzBlLWVhNDItNDNjMC04ZmVhLTU4NWQ5NDZjYjNiNA==";

        static async Task Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.Unicode;


            string? Token = await GetToken(ClientId, AuthorizationKey);

            if (Token == null)
            {
                Console.WriteLine("Не удалось получить токен");
                return;
            }


            List<Request.Message> DialogHistory = new List<Request.Message>();

            while (true)
            {
                Console.Write("Сообщение: ");
                string? Message = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(Message))
                {
                    continue;
                }

                if (Message.Equals("exit", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                DialogHistory.Add(new Request.Message
                {
                    role = "user",
                    content = Message
                });

                ResponseMessage? Answer = await GetAnswer(Token, DialogHistory);

                if (Answer != null && Answer.choices != null && Answer.choices.Count > 0)
                {
                    string replyText = Answer.choices[0].message.content;
                    Console.WriteLine("Ответ: " + replyText);

                    DialogHistory.Add(new Request.Message
                    {
                        role = "assistant",
                        content = replyText
                    });
                }
                else
                {
                    Console.WriteLine("Не удалось получить ответ от GigaChat");
                }
            }
        }

        public static async Task<string?> GetToken(string rqUID, string bearer)
        {
            string? ReturnToken = null;
            string Url = "https://ngw.devices.sberbank.ru:9443/api/v2/oauth";

            using (HttpClientHandler Handler = new HttpClientHandler())
            {
                Handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;

                using (HttpClient Client = new HttpClient(Handler))
                {
                    HttpRequestMessage Request = new HttpRequestMessage(HttpMethod.Post, Url);

                    Request.Headers.Add("Accept", "application/json");
                    Request.Headers.Add("RqUID", rqUID);
                    Request.Headers.Add("Authorization", $"Basic {bearer}");

                    var Data = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("scope", "GIGACHAT_API_PERS")
                    };

                    Request.Content = new FormUrlEncodedContent(Data);

                    HttpResponseMessage Response = await Client.SendAsync(Request);

                    if (Response.IsSuccessStatusCode)
                    {
                        string ResponseContent = await Response.Content.ReadAsStringAsync();
                        ResponseToken? Token = JsonConvert.DeserializeObject<ResponseToken>(ResponseContent);
                        ReturnToken = Token?.access_token;
                    }
                }
            }

            return ReturnToken;
        }

        public static async Task<ResponseMessage?> GetAnswer(string token, List<Request.Message> messages)
        {
            ResponseMessage? responseMessage = null;
            string Url = "https://gigachat.devices.sberbank.ru/api/v1/chat/completions";

            using (HttpClientHandler Handler = new HttpClientHandler())
            {
                Handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;

                using (HttpClient Client = new HttpClient(Handler))
                {
                    HttpRequestMessage Request = new HttpRequestMessage(HttpMethod.Post, Url);

                    Request.Headers.Add("Accept", "application/json");
                    Request.Headers.Add("Authorization", $"Bearer {token}");

                    Request DataRequest = new Request()
                    {
                        model = "GigaChat",
                        stream = false,
                        repetition_penalty = 1,
                        messages = messages
                    };

                    string JsonContent = JsonConvert.SerializeObject(DataRequest);
                    Request.Content = new StringContent(JsonContent, Encoding.UTF8, "application/json");

                    HttpResponseMessage Response = await Client.SendAsync(Request);

                    if (Response.IsSuccessStatusCode)
                    {
                        string ResponseContent = await Response.Content.ReadAsStringAsync();
                        responseMessage = JsonConvert.DeserializeObject<ResponseMessage>(ResponseContent);
                    }
                }
            }

            return responseMessage;
        }
    }
}
