using Azure.Storage.Queues;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using System.Net;

namespace AbcRetailCloud.Functions
{
    public class QueueGetMessagesFunction
    {
        private readonly QueueClient _queue;

        public QueueGetMessagesFunction(IConfiguration config)
        {
            var conn = config["AzureStorage:QueueConnection"];
            _queue = new QueueClient(conn, "ordersqueue");
            _queue.CreateIfNotExists();
        }

        [Function("GetQueueMessages")]
        public async Task<HttpResponseData> GetQueueMessages(
            [HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequestData req)
        {
            // ✅ Peek up to 10 messages
            var peeked = await _queue.PeekMessagesAsync(maxMessages: 10);
            var messages = peeked.Value
                .Where(m => !string.IsNullOrWhiteSpace(m.MessageText)) // filter out empty
                .Select(m => m.MessageText)
                .ToList();

            var res = req.CreateResponse(HttpStatusCode.OK);
            await res.WriteAsJsonAsync(messages);
            return res;
        }
    }
}
