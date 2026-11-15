using Microsoft.AspNetCore.Mvc;
using Portfolio.Context;
using Portfolio.Entities;

namespace Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ExperienceController : Controller
    {
        private readonly PortfolioContext _context;

        public ExperienceController(PortfolioContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult ExperienceList()
        {
            var values = _context.Experiences.ToList();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateExperience()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateExperience(Experience experience)
        {
            if (!ModelState.IsValid)
                return View(experience);

            _context.Experiences.Add(experience);
            _context.SaveChanges();

            TempData["Success"] = "Deneyim başarıyla eklendi.";

            return RedirectToAction("ExperienceList");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteExperience(int id)
        {
            var experience = _context.Experiences.Find(id);

            if (experience == null)
            {
                TempData["Error"] = "Deneyim bulunamadı.";
                return RedirectToAction("ExperienceList");
            }

            _context.Experiences.Remove(experience);
            _context.SaveChanges();

            TempData["Success"] = "Deneyim başarıyla silindi.";

            return RedirectToAction("ExperienceList");
        }

        [HttpGet]
        public IActionResult UpdateExperience(int id)
        {
            var value = _context.Experiences.Find(id);
            if(value == null)
            {
                TempData["Error"] = "Deneyim bulunamadı.";
                return RedirectToAction("ExperienceList");
            }
            return View(value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateExperience(Experience experience)
        {
            if (!ModelState.IsValid)
                return View(experience);

            _context.Experiences.Update(experience);
            _context.SaveChanges();

            TempData["Success"] = "Deneyim başarıyla güncellendi.";

            return RedirectToAction("ExperienceList");
        }
    }
}
