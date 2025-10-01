using Azure.Storage.Queues;
using AbcRetailCloud.Models;
using System.Text.Json;

namespace AbcRetailCloud.Services
{
    public class QueueService
    {
        private readonly QueueClient _queue;

        public QueueService(IConfiguration config)
        {
            var connection = config.GetValue<string>("AzureStorage:QueueConnection");

            _queue = new QueueClient(connection, "ordersqueue");
            _queue.CreateIfNotExists();
        }

        // Send raw message to the queue
        public async Task SendMessageAsync(string message)
        {
            await _queue.SendMessageAsync(message);
        }

        // For simple string display (legacy)
        public async Task<List<string>> PeekMessagesAsync()
        {
            var messages = await _queue.PeekMessagesAsync(10);
            return messages.Value.Select(m => m.MessageText).ToList();
        }

        // For processing and deleting queue messages
        public async Task<List<string>> ReceiveMessagesAsync(int maxMessages = 5)
        {
            var response = await _queue.ReceiveMessagesAsync(maxMessages);
            var messages = new List<string>();

            foreach (var msg in response.Value)
            {
                messages.Add(msg.MessageText);
                await _queue.DeleteMessageAsync(msg.MessageId, msg.PopReceipt); // Mark as processed
            }

            return messages;
        }

        // NEW: For displaying order objects in the Orders tab
        public async Task<List<string>> GetOrderMessagesAsync()
        {
            var peeked = await _queue.PeekMessagesAsync(10); // You can increase the number if needed
            return peeked.Value.Select(m => m.MessageText).ToList();
        }


    }
}
