//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace Project_sms.Controllers
//{
//    [ApiController]
//    public class AdminImageController : ControllerBase
//    {
//        private readonly string _imageFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "Admin_images");

//        [HttpGet("{fileName}")]
//        public async Task<IActionResult> GetImage(string fileName)
//        {
//            var filePath = Path.Combine(_imageFolderPath, fileName);

//            if (!System.IO.File.Exists(filePath))
//            {
//                return NotFound();
//            }

//            var imageFileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
//            return File(imageFileStream, "image/jpeg");
//        }
//    }
//}
