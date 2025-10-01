namespace AbcRetailCloud.Services.FunctionClients
{
    public class QueueFunctionClient
    {
        private readonly HttpClient _http;

        public QueueFunctionClient(HttpClient http)
        {
            _http = http;
        }

        // Send order message by calling the SendOrder Function
        public async Task SendOrderAsync(string orderJson)
        {
            using var content = new StringContent(orderJson, System.Text.Encoding.UTF8, "application/json");

            var response = await _http.PostAsync(
                "http://localhost:7245/api/SendOrder", content);

            response.EnsureSuccessStatusCode();
        }

        public async Task<List<string>> GetQueueMessages()
        {
            var response = await _http.GetFromJsonAsync<List<string>>(
                "http://localhost:7245/api/GetQueueMessages");
            return response ?? new List<string>();
        }

    }
}
