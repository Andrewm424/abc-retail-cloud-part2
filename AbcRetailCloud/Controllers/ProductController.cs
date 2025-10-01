using Microsoft.AspNetCore.Mvc;
using AbcRetailCloud.Models;
using AbcRetailCloud.Services.FunctionClients;

namespace AbcRetailCloud.Controllers
{
    [RoleAuthorize("Admin")]
    public class ProductController : Controller
    {
        private readonly TableFunctionClient _tableClient;
        private readonly FileFunctionClient _fileClient;

        public ProductController(TableFunctionClient tableClient, FileFunctionClient fileClient)
        {
            _tableClient = tableClient;
            _fileClient = fileClient;
        }

        public async Task<IActionResult> Index()
        {
            // ✅ Fetch all products via GetProducts Function
            var products = await _tableClient.GetProducts();
            return View(products);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            product.PartitionKey = "Product";
            product.RowKey ??= Guid.NewGuid().ToString();
            product.IsVisibleToCustomer = true;

            // ✅ Call InsertProduct Function
            await _tableClient.AddProduct(product);

            await _fileClient.SaveLogAsync(
                $"[INFO] {DateTime.UtcNow:u} — New product added: {product.Name}, Price: R{product.Price}, ID: {product.RowKey}");

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string rowKey)
        {
            // ✅ Call DeleteProduct Function
            await _tableClient.DeleteProduct(rowKey);

            await _fileClient.SaveLogAsync(
                $"[INFO] {DateTime.UtcNow:u} — Product deleted: {rowKey}");

            return RedirectToAction("Index");
        }
    }
}
