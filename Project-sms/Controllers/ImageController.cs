using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Threading.Tasks;

namespace Project_sms.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImageController : ControllerBase
    {
        private readonly string _webRootPath;

        public ImageController(IWebHostEnvironment env)
        {
            _webRootPath = env.WebRootPath;
        }

        [HttpGet("{folderName}/{fileName}")]
        public async Task<IActionResult> GetImage(string folderName, string fileName)
        {
            // Prevent directory traversal attacks
            if (folderName.Contains("..") || fileName.Contains(".."))
                return BadRequest("Invalid path.");

            var filePath = Path.Combine(_webRootPath, folderName, fileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound("Image not found.");

            var memory = new MemoryStream();
            using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                await stream.CopyToAsync(memory);
            }
            memory.Position = 0;

            // Detect content type
            string contentType = "application/octet-stream";
            var ext = Path.GetExtension(fileName).ToLower();
            if (ext == ".jpg" || ext == ".jpeg")
                contentType = "image/jpeg";
            else if (ext == ".png")
                contentType = "image/png";
            else if (ext == ".gif")
                contentType = "image/gif";

            return File(memory, contentType); // <- No filename = shown inline in browser
        }

    }
}
