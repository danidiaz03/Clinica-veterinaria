using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

public class OpenAIAgent : IOpenAIAgent
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey = "";

    public OpenAIAgent(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> ObtenerDiagnosticoAsync(string sintomas)
    {
        var requestBody = new
        {
            model = "llama-3.1-8b-instant",
            messages = new[]
            {
                new { 
                    role = "system", 
                    content = "Eres un veterinario profesional.Todo el contenido tiene que estar en español" 
                },
                new { 
                    role = "user", 
                    content = $"Dame un diagnóstico veterinario para este caso: {sintomas}." 
                }
            }
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        try
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "https://api.groq.com/openai/v1/chat/completions")
            {
                Content = content
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseContent);
            return doc.RootElement
                      .GetProperty("choices")[0]
                      .GetProperty("message")
                      .GetProperty("content")
                      .GetString()
                      ?.Trim();
        }
        catch (HttpRequestException)
        {
            return "No se pudo conectar con el servicio de IA Groq.";
        }
    }    
}
