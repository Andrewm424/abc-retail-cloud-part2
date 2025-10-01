using Microsoft.AspNetCore.Mvc;
using AbcRetailCloud.Services.FunctionClients;
using AbcRetailCloud.Models;

namespace AbcRetailCloud.Controllers
{
    [RoleAuthorize("Customer")]
    public class CustomerShopController : Controller
    {
        private readonly TableFunctionClient _tableClient;
        private readonly QueueFunctionClient _queueClient;
        private readonly FileFunctionClient _fileClient;

        public CustomerShopController(
            TableFunctionClient tableClient,
            QueueFunctionClient queueClient,
            FileFunctionClient fileClient)
        {
            _tableClient = tableClient;
            _queueClient = queueClient;
            _fileClient = fileClient;
        }

        public async Task<IActionResult> Index()
        {
            // ✅ Fetch visible products directly via Function
            var products = await _tableClient.GetVisibleProducts();
            ViewBag.BlobUrlBase = "https://abcretailstorage001.blob.core.windows.net/productimages/";

            return View(products);
        }

        [HttpPost]
        public async Task<IActionResult> Buy(string rowKey)
        {
            // ✅ Get product by RowKey from visible products
            var products = await _tableClient.GetVisibleProducts();
            var product = products.FirstOrDefault(p => p.RowKey == rowKey);

            if (product != null)
            {
                var order = new
                {
                    orderId = Guid.NewGuid().ToString(),
                    productId = product.RowKey,
                    name = product.Name,
                    price = product.Price,
                    status = "New"
                };

                var message = System.Text.Json.JsonSerializer.Serialize(order);
                await _queueClient.SendOrderAsync(message);

                var log = $"[ORDER] {DateTime.UtcNow:u} — Customer ordered: {product.Name}, R{product.Price}";
                await _fileClient.SaveLogAsync(log);

                TempData["Success"] = $"Order placed: {product.Name} for R{product.Price}!";
            }

            return RedirectToAction("Index");
        }
    }
}
