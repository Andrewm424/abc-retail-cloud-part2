using Azure.Data.Tables;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Text.Json;
using AbcRetailCloud.Models;  // ✅ Use shared Product model

namespace AbcRetailCloud.Functions
{
    public class TableProductFunctions
    {
        private readonly TableClient _tableClient;

        public TableProductFunctions(IConfiguration config)
        {
            var conn = config["AzureStorage:TableConnection"];
            _tableClient = new TableClient(conn, "CustomerTable");
            _tableClient.CreateIfNotExists();
        }

        [Function("InsertProduct")]
        public async Task<HttpResponseData> InsertProduct(
            [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req)
        {
            // ✅ Deserialize into shared Product model
            var product = await JsonSerializer.DeserializeAsync<Product>(
                req.Body,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            product.PartitionKey = "Product";
            product.RowKey ??= Guid.NewGuid().ToString();
            product.IsVisibleToCustomer = true;

            await _tableClient.AddEntityAsync(product);

            var res = req.CreateResponse(HttpStatusCode.OK);
            await res.WriteStringAsync($"✅ Product {product.Name} inserted");
            return res;
        }

        [Function("DeleteProduct")]
        public async Task<HttpResponseData> DeleteProduct(
            [HttpTrigger(AuthorizationLevel.Function, "delete")] HttpRequestData req)
        {
            var query = System.Web.HttpUtility.ParseQueryString(req.Url.Query);
            var rowKey = query["rowKey"];

            if (string.IsNullOrEmpty(rowKey))
            {
                var bad = req.CreateResponse(HttpStatusCode.BadRequest);
                await bad.WriteStringAsync("❌ Missing rowKey");
                return bad;
            }

            // ✅ Use fixed PartitionKey "Product"
            await _tableClient.DeleteEntityAsync("Product", rowKey);

            var res = req.CreateResponse(HttpStatusCode.OK);
            await res.WriteStringAsync($"✅ Product {rowKey} deleted successfully");
            return res;
        }
    }
}
