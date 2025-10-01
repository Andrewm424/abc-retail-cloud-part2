using Azure.Storage.Files.Shares;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using System.Net;

namespace AbcRetailCloud.Functions
{
    public class FileDownloadLogFunction
    {
        private readonly ShareClient _share;

        public FileDownloadLogFunction(IConfiguration config)
        {
            var conn = config["AzureStorage:FileConnection"];
            _share = new ShareClient(conn, "logs");
            _share.CreateIfNotExists();
        }

        [Function("DownloadLog")]
        public async Task<HttpResponseData> DownloadLog(
            [HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequestData req)
        {
            var query = System.Web.HttpUtility.ParseQueryString(req.Url.Query);
            var fileName = query["fileName"];

            if (string.IsNullOrWhiteSpace(fileName))
            {
                var bad = req.CreateResponse(HttpStatusCode.BadRequest);
                await bad.WriteStringAsync("❌ Missing or invalid fileName");
                return bad;
            }

            var directory = _share.GetRootDirectoryClient();
            var fileClient = directory.GetFileClient(fileName);

            if (!await fileClient.ExistsAsync())
            {
                var notFound = req.CreateResponse(HttpStatusCode.NotFound);
                await notFound.WriteStringAsync($"❌ File not found: {fileName}");
                return notFound;
            }

            var download = await fileClient.DownloadAsync();

            var res = req.CreateResponse(HttpStatusCode.OK);
            res.Headers.Add("Content-Type", "text/plain");
            res.Headers.Add("Content-Disposition", $"attachment; filename={fileName}"); // ✅ forces browser download
            await download.Value.Content.CopyToAsync(res.Body);
            return res;
        }
    }
}
