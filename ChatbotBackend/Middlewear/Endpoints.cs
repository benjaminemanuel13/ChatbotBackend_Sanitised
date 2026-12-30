using System.Text;

namespace ChatbotBackend.Middlewear
{
    public static class Endpoints
    {
        public static void MapEndpoints(this WebApplication app)
        {
            app.MapGet("/token", () =>
            {
                string key = Environment.GetEnvironmentVariable("AZURESPEECHKEY") ?? string.Empty;

                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", key);
                StringContent content = new StringContent("", Encoding.UTF8, "application/x-www-form-urlencoded");
                var res = client.PostAsync("https://uksouth.api.cognitive.microsoft.com/sts/v1.0/issueToken", content).Result;

                string message = res.Content.ReadAsStringAsync().Result;

                if (res.IsSuccessStatusCode)
                {
                    string json = res.Content.ReadAsStringAsync().Result;

                    return json;
                }
                else
                {

                }

                return message;
            });
        }
    }
}
