using Microsoft.AspNetCore.Mvc;
using Portfolio.Context;
using Portfolio.Entities;

namespace Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SkillController : Controller
    {
        private readonly PortfolioContext _context;
        public SkillController(PortfolioContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult SkillList()
        {
            var skills = _context.Skills.ToList();
            return View(skills);
        }

        [HttpGet]
        public IActionResult SkillAdd()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SkillAdd(Skill skill)
        {
            if (ModelState.IsValid)
            {
                var skillList = skill.Skills
                    .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim())
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .ToList();

                skill.Skills = System.Text.Json.JsonSerializer.Serialize(skillList);

                _context.Skills.Add(skill);
                _context.SaveChanges();

                TempData["Success"] = "Yetenek başarıyla eklendi.";

                return RedirectToAction("SkillList");
            }

            return View(skill);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SkillDelete(int id)
        {
            var skill = _context.Skills.Find(id);
            if (skill != null)
            {
                _context.Skills.Remove(skill);
                _context.SaveChanges();
                TempData["Success"] = "Yetenek başarıyla silindi.";
            }
            else
            {
                TempData["Error"] = "Yetenek bulunamadı.";
            }
            return RedirectToAction("SkillList");
        }

        [HttpGet]
        public IActionResult SkillUpdate(int id)
        {
            var skill = _context.Skills.Find(id);
            if (skill == null)
            {
                TempData["Error"] = "Yetenek bulunamadı.";
                return RedirectToAction("SkillList");
            }
            var skillList = System.Text.Json.JsonSerializer.Deserialize<List<string>>(skill.Skills);
            skill.Skills = string.Join(Environment.NewLine, skillList);
            return View(skill);
        }

        [HttpPost]
        public IActionResult SkillUpdate(Skill skill)
        {
            if (ModelState.IsValid)
            {
                var skillList = skill.Skills
                    .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim())
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .ToList();

                skill.Skills = System.Text.Json.JsonSerializer.Serialize(skillList);

                _context.Skills.Update(skill);
                _context.SaveChanges();

                TempData["Success"] = "Yetenek başarıyla güncellendi.";

                return RedirectToAction("SkillList");
            }

            return View(skill);
        }
    }
}