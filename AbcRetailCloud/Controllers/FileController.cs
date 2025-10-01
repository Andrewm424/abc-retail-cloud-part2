using Microsoft.AspNetCore.Mvc;
using AbcRetailCloud.Services.FunctionClients;

namespace AbcRetailCloud.Controllers
{
    public class FileController : Controller
    {
        private readonly FileFunctionClient _fileClient;

        public FileController(FileFunctionClient fileClient)
        {
            _fileClient = fileClient;
        }

        public async Task<IActionResult> Index()
        {
            // ✅ Fetch logs via ListLogs Function
            var logs = await _fileClient.ListLogs();
            return View(logs);
        }

        [HttpPost]
        public async Task<IActionResult> Save(string logMessage)
        {
            await _fileClient.SaveLogAsync(logMessage);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Download(string fileName)
        {
            var content = await _fileClient.DownloadLog(fileName);

            if (string.IsNullOrEmpty(content))
                return NotFound();

            return File(System.Text.Encoding.UTF8.GetBytes(content), "text/plain", fileName);
        }
    }
}
