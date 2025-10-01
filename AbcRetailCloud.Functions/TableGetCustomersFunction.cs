using Azure.Data.Tables;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Text.Json;
using AbcRetailCloud.Models;  // ✅ Use shared model

namespace AbcRetailCloud.Functions
{
    public class TableGetCustomersFunction
    {
        private readonly TableClient _tableClient;

        public TableGetCustomersFunction(IConfiguration config)
        {
            var conn = config["AzureStorage:TableConnection"];
            _tableClient = new TableClient(conn, "CustomerTable");
            _tableClient.CreateIfNotExists();
        }

        [Function("GetCustomers")]
        public async Task<HttpResponseData> GetCustomers(
            [HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequestData req)
        {
            // ✅ Query using shared Customer model
            var customers = _tableClient
                .Query<Customer>(c => c.PartitionKey == "Customer")
                .ToList();

            var res = req.CreateResponse(HttpStatusCode.OK);

            // ✅ Explicit camelCase serializer for consistency
            var json = JsonSerializer.Serialize(customers, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await res.WriteStringAsync(json);
            return res;
        }
    }
}
