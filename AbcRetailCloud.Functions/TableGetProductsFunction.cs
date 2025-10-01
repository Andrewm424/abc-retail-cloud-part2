using Azure.Data.Tables;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using System.Net;
using AbcRetailCloud.Models;  // ✅ Use shared Product model
using System.Text.Json;

namespace AbcRetailCloud.Functions
{
    public class TableGetProductsFunction
    {
        private readonly TableClient _tableClient;

        public TableGetProductsFunction(IConfiguration config)
        {
            var conn = config["AzureStorage:TableConnection"];
            _tableClient = new TableClient(conn, "CustomerTable");
            _tableClient.CreateIfNotExists();
        }

        [Function("GetProducts")]
        public async Task<HttpResponseData> GetProducts(
            [HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequestData req)
        {
            // ✅ Query Products using shared model
            var products = _tableClient
                .Query<Product>(p => p.PartitionKey == "Product")
                .ToList();

            var res = req.CreateResponse(HttpStatusCode.OK);

            // ✅ Explicit JSON serializer for consistency
            var json = JsonSerializer.Serialize(products, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await res.WriteStringAsync(json);
            return res;
        }
    }
}
