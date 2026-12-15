using Microsoft.AspNetCore.Mvc;
using Portfolio.Context;
using Portfolio.Entities;

namespace Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class EducationController : Controller
    {

        private readonly PortfolioContext _context;

        public EducationController(PortfolioContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult EducationList()
        {
            var education = _context.Educations.ToList();
            return View(education);
        }

        [HttpGet]
        public IActionResult EducationAdd()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EducationAdd(Education education)
        {
            if (ModelState.IsValid)
            {
                _context.Educations.Add(education);
                _context.SaveChanges();
                TempData["Success"] = "Yetenek başarıyla eklendi.";
                return RedirectToAction("EducationList");
            }
            return View(education);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EducationDelete(int id)
        {
            var education = _context.Educations.Find(id);
            if (education != null)
            {
                _context.Educations.Remove(education);
                _context.SaveChanges();
                TempData["Success"] = "Eğitim başarıyla silindi.";
            }
            else
            {
                TempData["Error"] = "Eğitim bulunamadı.";
            }
            return RedirectToAction("EducationList");
        }

        [HttpGet]
        public IActionResult EducationEdit(int id)
        {
            var education = _context.Educations.Find(id);
            if (education == null)
            {
                TempData["Error"] = "Eğitim bulunamadı.";
                return RedirectToAction("EducationList");
            }
            return View(education);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EducationEdit(Education education)
        {
            if (ModelState.IsValid)
            {
                _context.Educations.Update(education);
                _context.SaveChanges();
                TempData["Success"] = "Eğitim başarıyla güncellendi.";
                return RedirectToAction("EducationList");
            }
            return View(education);
        }
    }
}
