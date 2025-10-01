using Azure.Storage.Files.Shares;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Text;

namespace AbcRetailCloud.Functions
{
    public class FileFunction
    {
        private readonly ShareClient _share;

        public FileFunction(IConfiguration config)
        {
            var conn = config["AzureStorage:FileConnection"];
            _share = new ShareClient(conn, "logs");
            _share.CreateIfNotExists();
        }

        [Function("SaveLog")]
        public async Task<HttpResponseData> SaveLog(
            [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req)
        {
            var logText = await new StreamReader(req.Body).ReadToEndAsync();

            if (string.IsNullOrWhiteSpace(logText))
            {
                var bad = req.CreateResponse(HttpStatusCode.BadRequest);
                await bad.WriteStringAsync("❌ Log text cannot be empty");
                return bad;
            }

            var fileName = $"log_{DateTime.UtcNow:yyyyMMdd_HHmmss}.txt";

            var directory = _share.GetRootDirectoryClient();
            var file = directory.GetFileClient(fileName);

            byte[] data = Encoding.UTF8.GetBytes(logText);
            using var stream = new MemoryStream(data);

            await file.CreateAsync(data.Length);
            await file.UploadAsync(stream);

            var res = req.CreateResponse(HttpStatusCode.OK);
            await res.WriteStringAsync($"✅ Log saved: {fileName}");
            return res;
        }
    }
}
