using Azure.Storage.Blobs;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using System.Net;

namespace AbcRetailCloud.Functions
{
    public class BlobFunction
    {
        private readonly BlobContainerClient _container;

        public BlobFunction(IConfiguration config)
        {
            var conn = config["AzureStorage:BlobConnection"];
            var blobService = new BlobServiceClient(conn);
            _container = blobService.GetBlobContainerClient("productimages");
            _container.CreateIfNotExists();
        }

        [Function("UploadImage")]
        public async Task<HttpResponseData> UploadImage(
            [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req)
        {
            if (!req.Headers.TryGetValues("x-filename", out var headerValues))
            {
                var bad = req.CreateResponse(HttpStatusCode.BadRequest);
                await bad.WriteStringAsync("❌ Missing x-filename header");
                return bad;
            }

            var fileName = headerValues.FirstOrDefault();
            if (string.IsNullOrWhiteSpace(fileName))
            {
                var bad = req.CreateResponse(HttpStatusCode.BadRequest);
                await bad.WriteStringAsync("❌ Invalid file name");
                return bad;
            }

            var blobClient = _container.GetBlobClient(fileName);
            await blobClient.UploadAsync(req.Body, overwrite: true);

            var res = req.CreateResponse(HttpStatusCode.OK);
            await res.WriteStringAsync($"✅ Image uploaded: {fileName}");
            return res;
        }

        [Function("ListImages")]
        public async Task<HttpResponseData> ListImages(
            [HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequestData req)
        {
            var files = new List<string>();
            await foreach (var blob in _container.GetBlobsAsync())
            {
                files.Add($"{_container.Uri}/{blob.Name}");
            }

            var res = req.CreateResponse(HttpStatusCode.OK);
            await res.WriteAsJsonAsync(files);
            return res;
        }
    }
}
