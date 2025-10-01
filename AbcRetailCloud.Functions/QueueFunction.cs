using Azure.Storage.Queues;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using System.Net;

namespace AbcRetailCloud.Functions
{
    public class QueueFunction
    {
        private readonly QueueClient _queue;

        public QueueFunction(IConfiguration config)
        {
            var conn = config["AzureStorage:QueueConnection"];
            _queue = new QueueClient(conn, "ordersqueue");
            _queue.CreateIfNotExists();
        }

        [Function("SendOrder")]
        public async Task<HttpResponseData> SendOrder(
            [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req)
        {
            // ✅ Read body
            string body = await new StreamReader(req.Body).ReadToEndAsync();

            if (string.IsNullOrWhiteSpace(body))
            {
                var bad = req.CreateResponse(HttpStatusCode.BadRequest);
                await bad.WriteStringAsync("❌ Order body cannot be empty");
                return bad;
            }

            // ✅ Send to queue
            await _queue.SendMessageAsync(body);

            var res = req.CreateResponse(HttpStatusCode.OK);
            await res.WriteStringAsync("✅ Order placed in Queue");
            return res;
        }
    }
}
