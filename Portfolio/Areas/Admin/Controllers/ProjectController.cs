using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolio.Context;
using Portfolio.Entities;
using Portfolio.Helpers;

namespace Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProjectController : Controller
    {
        private readonly PortfolioContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProjectController(
            PortfolioContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public ActionResult ProjectList()
        {
            var projects = _context.Projects.Include(p => p.Category).ToList();
            ViewBag.Category = _context.Categories.ToList();

            return View(projects);
        }

        [HttpGet]
        public ActionResult ProjectCreate()
        {
            ViewBag.Category = _context.Categories.ToList();
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ProjectCreate(Project project, IFormFile imageFile)
        {
            // 1. Başlık kontrolü
            if (string.IsNullOrWhiteSpace(project.Title))
            {
                ModelState.AddModelError("Title", "Proje başlığı zorunludur.");
            }
            else if (project.Title.Length > 100)
            {
                ModelState.AddModelError("Title", "Proje başlığı en fazla 100 karakter olabilir.");
            }

            // 2. Açıklama kontrolü
            if (string.IsNullOrWhiteSpace(project.Description))
            {
                ModelState.AddModelError("Description", "Proje açıklaması zorunludur.");
            }
            else if (project.Description.Length > 1000)
            {
                ModelState.AddModelError("Description", "Açıklama en fazla 1000 karakter olabilir.");
            }

            // 3. GitHub bağlantısı kontrolü
            if (!string.IsNullOrWhiteSpace(project.GithubUrl))
            {
                if (!Uri.TryCreate(project.GithubUrl, UriKind.Absolute, out var githubUri) ||
                    (githubUri.Scheme != Uri.UriSchemeHttp &&
                     githubUri.Scheme != Uri.UriSchemeHttps))
                {
                    ModelState.AddModelError("GithubUrl", "Geçerli bir bağlantı adresi giriniz.");
                }
            }

            // 4. Kategori kontrolü
            var categoryExists = _context.Categories
                .Any(x => x.CategoryId == project.CategoryId);

            if (!categoryExists)
            {
                ModelState.AddModelError("CategoryId", "Geçerli bir kategori seçiniz.");
            }

            // 5. Görsel kontrolü
            if (!FileUploadHelper.ValidateFile(imageFile))
            {
                ModelState.AddModelError("imageFile", "Geçerli bir proje görseli seçiniz.");
            }

            // 6. Hatalar varsa SweetAlert ile göster
            if (!ModelState.IsValid)
            {
                TempData["Error"] = string.Join("<br>",
                    ModelState.Values
                        .SelectMany(x => x.Errors)
                        .Select(x => x.ErrorMessage));

                ViewBag.Category = _context.Categories.ToList();
                return View(project);
            }

            // 7. Görseli kaydet
            var imageUrl = await FileUploadHelper.SaveFileAsync(
                imageFile,
                _environment,
                "project"
            );

            if (imageUrl == null)
            {
                TempData["Error"] = "Görsel yüklenemedi. Lütfen tekrar deneyiniz.";
                ViewBag.Category = _context.Categories.ToList();
                return View(project);
            }

            // 8. Görsel yolunu projeye ata
            project.CoverImageUrl = imageUrl;

            // 9. Veritabanına kaydet
            _context.Projects.Add(project);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Proje başarıyla eklendi.";

            return RedirectToAction(nameof(ProjectList));
        }

        [HttpGet]
        public IActionResult ProjectUpdate(int id)
        {
            var project = _context.Projects.Find(id);

            if (project == null)
            {
                TempData["Error"] = "Güncellenecek proje bulunamadı.";
                return RedirectToAction(nameof(ProjectList));
            }

            ViewBag.Category = _context.Categories.ToList();

            return View(project);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProjectUpdate(Project project, IFormFile imageFile)
        {
            // 1. Mevcut projeyi bul
            var existingProject = _context.Projects.Find(project.ProjectId);

            if (existingProject == null)
            {
                TempData["Error"] = "Güncellenecek proje bulunamadı.";
                return RedirectToAction(nameof(ProjectList));
            }

            // 2. Başlık kontrolü
            if (string.IsNullOrWhiteSpace(project.Title))
            {
                ModelState.AddModelError("Title", "Proje başlığı zorunludur.");
            }
            else if (project.Title.Length > 100)
            {
                ModelState.AddModelError("Title", "Proje başlığı en fazla 100 karakter olabilir.");
            }

            // 3. Açıklama kontrolü
            if (string.IsNullOrWhiteSpace(project.Description))
            {
                ModelState.AddModelError("Description", "Proje açıklaması zorunludur.");
            }
            else if (project.Description.Length > 1000)
            {
                ModelState.AddModelError("Description", "Proje açıklaması en fazla 1000 karakter olabilir.");
            }

            // 4. GitHub bağlantısı kontrolü
            if (!string.IsNullOrWhiteSpace(project.GithubUrl))
            {
                if (!Uri.TryCreate(project.GithubUrl, UriKind.Absolute, out var githubUri) ||
                    (githubUri.Scheme != Uri.UriSchemeHttp &&
                     githubUri.Scheme != Uri.UriSchemeHttps))
                {
                    ModelState.AddModelError("GithubUrl", "Geçerli bir bağlantı adresi giriniz.");
                }
            }

            // 5. Kategori kontrolü
            var categoryExists = _context.Categories
                .Any(x => x.CategoryId == project.CategoryId);

            if (!categoryExists)
            {
                ModelState.AddModelError("CategoryId", "Geçerli bir kategori seçiniz.");
            }

            // 6. Yeni görsel seçilmişse kontrol et
            if (imageFile != null && imageFile.Length > 0)
            {
                if (!FileUploadHelper.ValidateFile(imageFile))
                {
                    ModelState.AddModelError("imageFile", "Geçerli bir proje görseli seçiniz.");
                }
            }

            // 7. Hatalar varsa formu tekrar göster
            if (!ModelState.IsValid)
            {
                ViewBag.Category = _context.Categories.ToList();
                return View(project);
            }

            // 8. Eski görsel yolunu sakla
            var oldImageUrl = existingProject.CoverImageUrl;

            // 9. Yeni görsel seçilmişse kaydet
            if (imageFile != null && imageFile.Length > 0)
            {
                var imageUrl = await FileUploadHelper.SaveFileAsync(
                    imageFile,
                    _environment,
                    "project"
                );

                if (imageUrl == null)
                {
                    TempData["Error"] = "Yeni görsel yüklenemedi.";
                    ViewBag.Category = _context.Categories.ToList();
                    return View(project);
                }

                existingProject.CoverImageUrl = imageUrl;
            }

            // 10. Proje bilgilerini güncelle
            existingProject.Title = project.Title;
            existingProject.Description = project.Description;
            existingProject.GithubUrl = project.GithubUrl;
            existingProject.CategoryId = project.CategoryId;

            // 11. Veritabanına kaydet
            await _context.SaveChangesAsync();

            // 12. Yeni görsel yüklendiyse eski görseli sil
            if (imageFile != null && imageFile.Length > 0 &&
                !string.IsNullOrEmpty(oldImageUrl))
            {
                var oldImagePath = Path.Combine(
                    _environment.WebRootPath,
                    oldImageUrl.TrimStart('/')
                        .Replace("/", Path.DirectorySeparatorChar.ToString())
                );

                if (System.IO.File.Exists(oldImagePath))
                {
                    System.IO.File.Delete(oldImagePath);
                }
            }

            TempData["Success"] = "Proje başarıyla güncellendi.";

            return RedirectToAction(nameof(ProjectList));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ProjectDelete(int id)
        {
            // 1. Silinecek projeyi bul
            var project = _context.Projects.Find(id);

            if (project == null)
            {
                TempData["Error"] = "Silinecek proje bulunamadı.";
                return RedirectToAction(nameof(ProjectList));
            }

            // 2. Görsel yolunu sakla
            var imageUrl = project.CoverImageUrl;

            // 3. Projeyi veritabanından sil
            _context.Projects.Remove(project);
            _context.SaveChanges();

            // 4. Görsel dosyasını sil
            if (!string.IsNullOrEmpty(imageUrl))
            {
                var imagePath = Path.Combine(
                    _environment.WebRootPath,
                    imageUrl.TrimStart('/')
                        .Replace("/", Path.DirectorySeparatorChar.ToString())
                );

                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

            TempData["Success"] = "Proje başarıyla silindi.";

            return RedirectToAction(nameof(ProjectList));
        }


    }
}
