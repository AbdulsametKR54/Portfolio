
using Microsoft.AspNetCore.Mvc;
using Portfolio.Context;
using Portfolio.Entities;
using Portfolio.Helpers;

namespace Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AboutController : Controller
    {
        private readonly PortfolioContext _context;
        private readonly IWebHostEnvironment _environment;

        public AboutController(
            PortfolioContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public IActionResult AboutEdit()
        {
            var about = _context.Abouts.FirstOrDefault();

            if (about == null)
            {
                about = new About();
            }

            return View(about);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AboutEdit(About about)
        {
            if (!ModelState.IsValid)
            {
                return View(about);
            }

            var existingAbout = _context.Abouts.FirstOrDefault();

            if (existingAbout != null)
            {
                existingAbout.NameSurname = about.NameSurname;
                existingAbout.JobTitle = about.JobTitle;
                existingAbout.Location = about.Location;
                existingAbout.Expert = about.Expert;
                existingAbout.Email = about.Email;
                existingAbout.Description = about.Description;
                existingAbout.OpenToWork = about.OpenToWork;
            }
            else
            {
                _context.Abouts.Add(about);
            }

            _context.SaveChanges();

            TempData["Success"] = "Hakkımda bilgileri başarıyla güncellendi.";

            return RedirectToAction(nameof(AboutEdit));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AboutImageUpload(IFormFile imageFile)
        {
            if (!FileUploadHelper.ValidateFile(imageFile))
            {
                TempData["Error"] = "Geçersiz dosya. JPG, JPEG, PNG veya WEBP formatında ve en fazla 5 MB boyutunda fotoğraf seçin.";
                return RedirectToAction(nameof(AboutEdit));
            }

            var imageUrl = await FileUploadHelper.SaveFileAsync(
                imageFile,
                _environment,
                "herosection"
            );

            if (imageUrl == null)
            {
                TempData["Error"] = "Fotoğraf yüklenemedi. Dosya içeriğini kontrol edin.";
                return RedirectToAction(nameof(AboutEdit));
            }

            var heroSection = _context.HeroSections.FirstOrDefault();

            if (heroSection == null)
            {
                System.IO.File.Delete(Path.Combine(
                    _environment.WebRootPath,
                    "images",
                    "herosection",
                    Path.GetFileName(imageUrl)
                ));

                TempData["Error"] = "Önce Hero Section kaydını oluşturmalısınız.";
                return RedirectToAction(nameof(AboutEdit));
            }

            var oldImageUrl = heroSection.Image;
            heroSection.Image = imageUrl;

            try
            {
                _context.SaveChanges();
            }
            catch
            {
                var newFilePath = Path.Combine(
                    _environment.WebRootPath,
                    "images",
                    "herosection",
                    Path.GetFileName(imageUrl)
                );

                if (System.IO.File.Exists(newFilePath))
                {
                    System.IO.File.Delete(newFilePath);
                }

                throw;
            }

            DeleteOldAboutImage(oldImageUrl);

            TempData["Success"] = "Profil fotoğrafı başarıyla güncellendi.";

            return RedirectToAction(nameof(AboutEdit));
        }

        private void DeleteOldAboutImage(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
                return;

            if (!imageUrl.StartsWith(
                "/images/herosection/",
                StringComparison.OrdinalIgnoreCase))
                return;

            var fileName = Path.GetFileName(imageUrl);

            var filePath = Path.Combine(
                _environment.WebRootPath,
                "images",
                "herosection",
                fileName
            );

            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }
    }
}
