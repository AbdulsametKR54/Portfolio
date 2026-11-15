using Microsoft.AspNetCore.Mvc;

namespace Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CvController : Controller
    {
        [HttpGet]
        public IActionResult UploadCv()
        {
            var cvPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "cv", "Abdulsamet-CV.pdf");
            bool exists = System.IO.File.Exists(cvPath);

            ViewBag.CvExists = exists;
            if (exists)
            {
                var fileInfo = new FileInfo(cvPath);
                ViewBag.LastModified = fileInfo.LastWriteTime.ToString("dd.MM.yyyy HH:mm");
                ViewBag.FileSize = $"{Math.Round(fileInfo.Length / 1024.0, 1)} KB";
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadCv(IFormFile? cvFile)
        {
            if (cvFile == null || cvFile.Length == 0)
            {
                TempData["Error"] = "Lütfen bir PDF dosyası seçiniz.";
                return RedirectToAction("UploadCv");
            }

            // Dosya uzantısı kontrolü
            var extension = Path.GetExtension(cvFile.FileName).ToLowerInvariant();
            if (extension != ".pdf")
            {
                TempData["Error"] = "Yalnızca PDF formatında dosya yükleyebilirsiniz.";
                return RedirectToAction("UploadCv");
            }

            try
            {
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "cv");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // Ana sayfada inen dosya adı neyse doğrudan onun üzerine yazar
                var filePath = Path.Combine(folderPath, "Abdulsamet-CV.pdf");

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await cvFile.CopyToAsync(stream);
                }

                TempData["Success"] = "true";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Dosya yüklenirken bir hata oluştu: " + ex.Message;
            }

            return RedirectToAction("UploadCv");
        }
    }
}