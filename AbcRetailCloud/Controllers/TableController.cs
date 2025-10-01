using Microsoft.AspNetCore.Mvc;
using AbcRetailCloud.Models;
using AbcRetailCloud.Services.FunctionClients;

namespace AbcRetailCloud.Controllers
{
    public class TableController : Controller
    {
        private readonly TableFunctionClient _tableClient;
        private readonly FileFunctionClient _fileClient;

        public TableController(TableFunctionClient tableClient, FileFunctionClient fileClient)
        {
            _tableClient = tableClient;
            _fileClient = fileClient;
        }

        public async Task<IActionResult> Index()
        {
            // ✅ Fetch customers from GetCustomers Function
            var customers = await _tableClient.GetCustomers();
            return View(customers);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Customer customer)
        {
            // ✅ Insert customer via Function
            await _tableClient.AddCustomer(customer);

            // Log creation
            var logMessage = $"[INFO] {DateTime.UtcNow:u} — New customer created: {customer.Name}, Email: {customer.Email}";
            await _fileClient.SaveLogAsync(logMessage);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string rowKey)
        {
            // ✅ Delete customer via Function
            await _tableClient.DeleteCustomer(rowKey);

            // Log deletion
            var log = $"[INFO] {DateTime.UtcNow:u} — Customer deleted: {rowKey}";
            await _fileClient.SaveLogAsync(log);

            return RedirectToAction("Index");
        }
    }
}
