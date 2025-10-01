namespace AbcRetailCloud.Services.FunctionClients
{
    public class FileFunctionClient
    {
        private readonly HttpClient _http;

        public FileFunctionClient(HttpClient http)
        {
            _http = http;
        }

        // Save a log message by calling the SaveLog Function
        public async Task SaveLogAsync(string logMessage)
        {
            using var content = new StringContent(logMessage, System.Text.Encoding.UTF8, "text/plain");

            var response = await _http.PostAsync(
                "http://localhost:7245/api/SaveLog", content);

            response.EnsureSuccessStatusCode();
        }

        public async Task<List<string>> ListLogs()
        {
            var response = await _http.GetFromJsonAsync<List<string>>(
                "http://localhost:7245/api/ListLogs");
            return response ?? new List<string>();
        }

        public async Task<string> DownloadLog(string fileName)
        {
            var response = await _http.GetAsync($"http://localhost:7245/api/DownloadLog?fileName={fileName}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

    }
}
