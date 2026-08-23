using System.Net.Http.Json;

namespace InsightTI.Agent.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;

    public ApiService()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5287")
        };
    }

    public async Task SendInventoryAsync(ComputerInfo computer)
    {
        HttpResponseMessage response =
            await _httpClient.PostAsJsonAsync(
                "/api/inventory",
                computer);

        if (response.IsSuccessStatusCode)
        {
            Console.WriteLine("Inventário enviado para a API com sucesso.");
        }
        else
        {
            Console.WriteLine(
                $"Erro ao enviar inventário. Status: {response.StatusCode}");
        }
    }
}
