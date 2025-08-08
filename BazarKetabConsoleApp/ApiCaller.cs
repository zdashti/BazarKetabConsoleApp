using System.Text.Json;

namespace BazarKetabConsoleApp
{
    public class ApiCaller
    {
        private readonly HttpClient _httpClient;

        public ApiCaller()
        {
            _httpClient = new HttpClient();
        }

        public async Task<MyApiResponse> CallApiAndDeserializeAsync(string apiUrl)
        {
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(apiUrl);
                response.EnsureSuccessStatusCode(); // Throws an exception if the HTTP response status is not successful.

                string jsonString = await response.Content.ReadAsStringAsync();

                // Deserialize the JSON string to your C# class
                MyApiResponse? data = JsonSerializer.Deserialize<MyApiResponse>(jsonString);

                return data;
            }
            catch (HttpRequestException e)
            {
                // Handle HTTP errors (e.g., network issues, API not found)
                Console.WriteLine($"Request error: {e.Message}");
                return null;
            }
            catch (JsonException e)
            {
                // Handle JSON deserialization errors
                Console.WriteLine($"JSON deserialization error: {e.Message}");
                return null;
            }
        }
    }
}



