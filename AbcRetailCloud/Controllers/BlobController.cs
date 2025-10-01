using Microsoft.AspNetCore.Mvc;
using AbcRetailCloud.Services.FunctionClients;

namespace AbcRetailCloud.Controllers
{
    public class BlobController : Controller
    {
        private readonly BlobFunctionClient _blobClient;
        private readonly FileFunctionClient _fileClient;

        public BlobController(BlobFunctionClient blobClient, FileFunctionClient fileClient)
        {
            _blobClient = blobClient;
            _fileClient = fileClient;
        }

        public async Task<IActionResult> Index()
        {
            // ✅ Fetch images via Function
            var images = await _blobClient.ListImagesAsync();
            return View(images);
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file != null)
            {
                await _blobClient.UploadImageAsync(file);

                var log = $"[INFO] {DateTime.UtcNow:u} — Uploaded image to Blob: {file.FileName}";
                await _fileClient.SaveLogAsync(log);
            }

            return RedirectToAction("Index");
        }
    }
}
