using Azure.Storage.Files.Shares;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using System.Net;

namespace AbcRetailCloud.Functions
{
    public class FileListLogsFunction
    {
        private readonly ShareClient _share;

        public FileListLogsFunction(IConfiguration config)
        {
            var conn = config["AzureStorage:FileConnection"];
            _share = new ShareClient(conn, "logs");
            _share.CreateIfNotExists();
        }

        [Function("ListLogs")]
        public async Task<HttpResponseData> ListLogs(
            [HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequestData req)
        {
            var directory = _share.GetRootDirectoryClient();
            var files = new List<string>();

            if (await directory.ExistsAsync())
            {
                await foreach (var item in directory.GetFilesAndDirectoriesAsync())
                {
                    if (!item.IsDirectory)
                        files.Add(item.Name);
                }
            }

            var res = req.CreateResponse(HttpStatusCode.OK);
            await res.WriteAsJsonAsync(files);
            return res;
        }
    }
}
