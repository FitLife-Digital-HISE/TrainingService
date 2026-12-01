namespace TrainingService.Clients;

public class UserServiceClient
{
    private readonly HttpClient _httpClient;
    public UserServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    public async Task<Models.User?> GetUserAsync(int userId)
    {
        var response = await _httpClient.GetAsync($"user/{userId}");
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Models.User>();
    }
}