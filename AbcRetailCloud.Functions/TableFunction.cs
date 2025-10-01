using Azure.Data.Tables;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Text.Json;

namespace AbcRetailCloud.Functions
{
    public class TableFunction
    {
        private readonly TableClient _tableClient;

        public TableFunction(IConfiguration config)
        {
            var conn = config["AzureStorage:TableConnection"];
            _tableClient = new TableClient(conn, "CustomerTable");
            _tableClient.CreateIfNotExists();
        }

        [Function("InsertCustomerV2")]
        public async Task<HttpResponseData> InsertCustomer(
            [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req)
        {
            var customer = await JsonSerializer.DeserializeAsync<CustomerEntity>(req.Body);
            customer.PartitionKey = "Customer";
            customer.RowKey = Guid.NewGuid().ToString();

            await _tableClient.AddEntityAsync(customer);

            var res = req.CreateResponse(HttpStatusCode.OK);
            await res.WriteStringAsync("✅ Customer stored in Table Storage");
            return res;
        }
    }
}
