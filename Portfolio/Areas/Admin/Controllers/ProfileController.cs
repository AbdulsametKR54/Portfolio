using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Portfolio.Context;
using Portfolio.Entities;
using Portfolio.Helpers;
using System.IO;

namespace Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProfileController : Controller
    {
        private readonly PortfolioContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProfileController(
            PortfolioContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // PROFİL SAYFASI
        [HttpGet]
        public IActionResult ProfileEdit()
        {
            var heroSection = _context.HeroSections.FirstOrDefault();

            if (heroSection == null)
            {
                heroSection = new HeroSection
                {
                    Title = "Merhaba, Hoş Geldiniz!",
                    SubTitle = "Ad Soyad",
                    Description = "Kendimi ve çalışmalarımı burada tanıtıyorum.",
                    Image = null
                };

                _context.HeroSections.Add(heroSection);
            }

            var contact = _context.Contacts.FirstOrDefault();

            if (contact == null)
            {
                contact = new Contact
                {
                    Description = "Benimle iletişime geçebilirsiniz.",
                    Email = "example@mail.com",
                    Linkedn = "",
                    Github = "",
                    Location = "Türkiye",
                    SubDescription = "Sorularınız ve iş birlikleri için bana ulaşabilirsiniz."
                };

                _context.Contacts.Add(contact);
            }

            _context.SaveChanges();

            ViewBag.HeroSection = heroSection;
            ViewBag.Contact = contact;

            return View();
        }

        // HERO SECTION GÜNCELLEME
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult HeroSectionUpdate(HeroSection heroSection)
        {
            var existingHeroSection = _context.HeroSections
                .FirstOrDefault();

            if (existingHeroSection == null)
            {
                TempData["Error"] = "Hero Section kaydı bulunamadı.";
                return RedirectToAction(nameof(ProfileEdit));
            }

            existingHeroSection.Title = heroSection.Title;
            existingHeroSection.SubTitle = heroSection.SubTitle;
            existingHeroSection.Description = heroSection.Description;

            _context.SaveChanges();

            TempData["Success"] = "Hero Section bilgileri başarıyla güncellendi.";

            return RedirectToAction(nameof(ProfileEdit));
        }

        // CONTACT GÜNCELLEME
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ContactUpdate(Contact contact)
        {
            var existingContact = _context.Contacts
                .FirstOrDefault();

            if (existingContact == null)
            {
                TempData["Error"] = "İletişim kaydı bulunamadı.";
                return RedirectToAction(nameof(ProfileEdit));
            }

            existingContact.Description = contact.Description;
            existingContact.Email = contact.Email;
            existingContact.Linkedn = contact.Linkedn;
            existingContact.Github = contact.Github;
            existingContact.Location = contact.Location;
            existingContact.SubDescription = contact.SubDescription;

            _context.SaveChanges();

            TempData["Success"] = "İletişim bilgileri başarıyla güncellendi.";

            return RedirectToAction(nameof(ProfileEdit));
        }

        // HERO SECTION FOTOĞRAF YÜKLEME
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HeroImageUpload(IFormFile imageFile)
        {
            if (!FileUploadHelper.ValidateFile(imageFile))
            {
                TempData["Error"] = "Geçersiz dosya. JPG, JPEG, PNG veya WEBP formatında ve en fazla 5 MB boyutunda fotoğraf seçin.";
                return RedirectToAction(nameof(ProfileEdit));
            }

            var imageUrl = await FileUploadHelper.SaveFileAsync(
                imageFile,
                _environment,
                "herosection"
            );

            if (imageUrl == null)
            {
                TempData["Error"] = "Fotoğraf yüklenemedi. Dosya içeriğini kontrol edin.";
                return RedirectToAction(nameof(ProfileEdit));
            }

            var heroSection = _context.HeroSections.FirstOrDefault();

            if (heroSection == null)
            {
                DeleteNewImage(imageUrl);

                TempData["Error"] = "Önce Hero Section kaydını oluşturmalısınız.";
                return RedirectToAction(nameof(ProfileEdit));
            }

            var oldImageUrl = heroSection.Image;
            heroSection.Image = imageUrl;

            try
            {
                _context.SaveChanges();
            }
            catch
            {
                DeleteNewImage(imageUrl);
                throw;
            }

            DeleteOldHeroImage(oldImageUrl);

            TempData["Success"] = "Profil fotoğrafı başarıyla güncellendi.";

            return RedirectToAction(nameof(ProfileEdit));
        }

        // YENİ YÜKLENEN FOTOĞRAFI SİLME
        private void DeleteNewImage(string imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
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

        // ESKİ FOTOĞRAFI SİLME
        private void DeleteOldHeroImage(string? imageUrl)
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
