using Azure.Storage.Files.Shares;
using System.Text;

namespace AbcRetailCloud.Services
{
    public class FileService
    {
        private readonly ShareClient _shareClient;

        public FileService(IConfiguration config)
        {
            var connection = config["AzureStorage:FileConnection"];
            _shareClient = new ShareClient(connection, "logs");
            _shareClient.CreateIfNotExists();
        }

        public async Task SaveLogAsync(string logText)
        {
            var directory = _shareClient.GetRootDirectoryClient();
            var fileName = $"log_{DateTime.UtcNow:yyyyMMdd_HHmmss}.txt";
            var fileClient = directory.GetFileClient(fileName);

            byte[] data = Encoding.UTF8.GetBytes(logText);
            using var stream = new MemoryStream(data);

            await fileClient.CreateAsync(data.Length);
            await fileClient.UploadAsync(stream);
        }

        public async Task<List<string>> ListLogsAsync()
        {
            var directory = _shareClient.GetRootDirectoryClient();
            var logs = new List<string>();

            await foreach (var item in directory.GetFilesAndDirectoriesAsync())
            {
                logs.Add(item.Name);
            }

            return logs;
        }

        public async Task<Stream> DownloadLogAsync(string fileName)
        {
            var directory = _shareClient.GetRootDirectoryClient();
            var fileClient = directory.GetFileClient(fileName);

            if (await fileClient.ExistsAsync())
            {
                var download = await fileClient.DownloadAsync();
                return download.Value.Content;
            }

            return null!;
        }

    }
}
