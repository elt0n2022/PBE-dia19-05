using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

public class TaskService {
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "http://10.0.2.2:5133/api/"; // URL apropriada para o Emulador Android

    public TaskService() {
        _httpClient = new HttpClient();
    }

    public async Task<List<Tarefa>> GetTarefasAsync() {
        var token = await SecureStorage.Default.GetAsync("jwt_token");
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        
        var response = await _httpClient.GetAsync($"{BaseUrl}tarefa");
        if (response.IsSuccessStatusCode) {
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Tarefa>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        return new List<Tarefa>();
    }
    
    // Métodos Post e Delete implementados analogamente usando o cabeçalho Bearer Token...
}