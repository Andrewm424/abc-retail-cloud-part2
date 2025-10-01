using Azure.Data.Tables;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using System.Net;
using AbcRetailCloud.Models;  // ✅ Use shared Product model
using System.Text.Json;

namespace AbcRetailCloud.Functions
{
    public class TableGetVisibleProductsFunction
    {
        private readonly TableClient _tableClient;

        public TableGetVisibleProductsFunction(IConfiguration config)
        {
            var conn = config["AzureStorage:TableConnection"];
            _tableClient = new TableClient(conn, "CustomerTable");
            _tableClient.CreateIfNotExists();
        }

        [Function("GetVisibleProducts")]
        public async Task<HttpResponseData> GetVisibleProducts(
            [HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequestData req)
        {
            // ✅ Query only visible products using shared Product model
            var products = _tableClient
                .Query<Product>(p => p.PartitionKey == "Product" && p.IsVisibleToCustomer)
                .ToList();

            var res = req.CreateResponse(HttpStatusCode.OK);

            // ✅ Explicit JSON serialization with camelCase
            var json = JsonSerializer.Serialize(products, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await res.WriteStringAsync(json);
            return res;
        }
    }
}
