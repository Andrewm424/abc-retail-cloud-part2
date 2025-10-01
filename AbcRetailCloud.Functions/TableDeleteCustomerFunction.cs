using Azure.Data.Tables;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using System.Net;

namespace AbcRetailCloud.Functions
{
    public class TableDeleteCustomerFunction
    {
        private readonly TableClient _tableClient;

        public TableDeleteCustomerFunction(IConfiguration config)
        {
            var conn = config["AzureStorage:TableConnection"];
            _tableClient = new TableClient(conn, "CustomerTable");
            _tableClient.CreateIfNotExists();
        }

        [Function("DeleteCustomer")]
        public async Task<HttpResponseData> DeleteCustomer(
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

            // ✅ Always use "Customer" as PartitionKey
            await _tableClient.DeleteEntityAsync("Customer", rowKey);

            var res = req.CreateResponse(HttpStatusCode.OK);
            await res.WriteStringAsync($"✅ Customer {rowKey} deleted successfully");
            return res;
        }
    }
}
