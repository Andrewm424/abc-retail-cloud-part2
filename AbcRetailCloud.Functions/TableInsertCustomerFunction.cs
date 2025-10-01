using Azure.Data.Tables;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Text.Json;
using AbcRetailCloud.Models;  // ✅ Use shared Customer model

namespace AbcRetailCloud.Functions
{
    public class TableInsertCustomerFunction
    {
        private readonly TableClient _tableClient;

        public TableInsertCustomerFunction(IConfiguration config)
        {
            var conn = config["AzureStorage:TableConnection"];
            _tableClient = new TableClient(conn, "CustomerTable");
            _tableClient.CreateIfNotExists();
        }

        [Function("InsertCustomer")]
        public async Task<HttpResponseData> InsertCustomer(
            [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req)
        {
            // Deserialize JSON body into Customer model (case-insensitive)
            var customer = await JsonSerializer.DeserializeAsync<Customer>(
                req.Body,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            // Ensure keys are always set
            customer.PartitionKey = "Customer";
            customer.RowKey = Guid.NewGuid().ToString();

            await _tableClient.AddEntityAsync(customer);

            var res = req.CreateResponse(HttpStatusCode.OK);
            await res.WriteStringAsync($"✅ Customer {customer.Name} stored in Table Storage");
            return res;
        }
    }
}
