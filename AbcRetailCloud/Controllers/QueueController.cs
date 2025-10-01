using Microsoft.AspNetCore.Mvc;
using AbcRetailCloud.Services.FunctionClients;

namespace AbcRetailCloud.Controllers
{
    public class QueueController : Controller
    {
        private readonly QueueFunctionClient _queueClient;
        private readonly FileFunctionClient _fileClient;

        public QueueController(QueueFunctionClient queueClient, FileFunctionClient fileClient)
        {
            _queueClient = queueClient;
            _fileClient = fileClient;
        }

        public async Task<IActionResult> Index()
        {
            // ✅ Fetch queue messages via Function
            var orders = await _queueClient.GetQueueMessages();
            return View(orders);
        }

        [HttpPost]
        public async Task<IActionResult> Send(string message)
        {
            await _queueClient.SendOrderAsync(message);

            var log = $"[INFO] {DateTime.UtcNow:u} — Queue message sent: {message}";
            await _fileClient.SaveLogAsync(log);

            return RedirectToAction("Index");
        }
    }
}
