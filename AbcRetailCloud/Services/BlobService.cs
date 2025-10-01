using Azure.Storage.Blobs;

namespace AbcRetailCloud.Services
{
    public class BlobService
    {
        private readonly BlobContainerClient _container;

        public BlobService(IConfiguration config)
        {
            var connection = config["AzureStorage:BlobConnection"];
            var serviceClient = new BlobServiceClient(connection);
            _container = serviceClient.GetBlobContainerClient("productimages");
            _container.CreateIfNotExists();
        }

        public async Task UploadImageAsync(IFormFile file)
        {
            var blobClient = _container.GetBlobClient(file.FileName);
            using var stream = file.OpenReadStream();
            await blobClient.UploadAsync(stream, overwrite: true);
        }

        public async Task<List<string>> ListImagesAsync()
        {
            var results = new List<string>();
            await foreach (var blob in _container.GetBlobsAsync())
            {
                results.Add(_container.Uri + "/" + blob.Name);
            }
            return results;
        }
    }
}
