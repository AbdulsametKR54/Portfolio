
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolio.Context;
using Portfolio.Entities;

namespace Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly PortfolioContext _context;

        public CategoryController(PortfolioContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult CategoryList()
        {
            var categories = _context.Categories.ToList();
            return View(categories);
        }

        [HttpGet]
        public IActionResult CategoryAdd()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CategoryAdd(Category category)
        {
            if (ModelState.IsValid)
            {
                _context.Categories.Add(category);
                _context.SaveChanges();

                TempData["Success"] = "Kategori başarıyla eklendi.";
                return RedirectToAction(nameof(CategoryList));
            }

            return View(category);
        }

        [HttpGet]
        public IActionResult CategoryEdit(int id)
        {
            var category = _context.Categories.Find(id);

            if (category == null)
            {
                TempData["Error"] = "Kategori bulunamadı.";
                return NotFound();
            }

            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CategoryEdit(Category category)
        {
            if (ModelState.IsValid)
            {
                var existingCategory = _context.Categories
                    .Find(category.CategoryId);

                if (existingCategory == null)
                {
                    TempData["Error"] = "Kategori bulunamadı.";
                    return NotFound();
                }

                existingCategory.CategoryName = category.CategoryName;

                _context.SaveChanges();

                TempData["Success"] = "Kategori başarıyla güncellendi.";
                return RedirectToAction(nameof(CategoryList));
            }

            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CategoryDelete(int id)
        {
            var category = _context.Categories.Find(id);

            if (category == null)
            {
                TempData["Error"] = "Kategori bulunamadı.";
                return NotFound();
            }

            // Kategoriye bağlı proje olup olmadığını kontrol et.
            bool hasProjects = _context.Entry(category)
                .Collection(c => c.Projects)
                .Query()
                .Any();

            if (hasProjects)
            {
                TempData["Error"] =
                    "Bu kategoriye bağlı projeler bulunduğu için silinemez. Önce projelerin kategorisini değiştirin veya projeleri silin.";

                return RedirectToAction(nameof(CategoryList));
            }

            _context.Categories.Remove(category);
            _context.SaveChanges();

            TempData["Success"] = "Kategori başarıyla silindi.";
            return RedirectToAction(nameof(CategoryList));
        }
    }
}
