namespace AbcRetailCloud.Services.FunctionClients
{
    public class BlobFunctionClient
    {
        private readonly HttpClient _http;

        public BlobFunctionClient(HttpClient http)
        {
            _http = http;
        }

        public async Task UploadImageAsync(IFormFile file)
        {
            var content = new StreamContent(file.OpenReadStream());
            content.Headers.Add("x-filename", file.FileName);

            var response = await _http.PostAsync(
                "http://localhost:7245/api/UploadImage", content);

            response.EnsureSuccessStatusCode();
        }

        public async Task<List<string>> ListImagesAsync()
        {
            var images = await _http.GetFromJsonAsync<List<string>>(
                "http://localhost:7245/api/ListImages");

            return images ?? new List<string>();
        }
    }
}
