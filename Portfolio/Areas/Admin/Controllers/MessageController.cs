using Microsoft.AspNetCore.Mvc;
using Portfolio.Context;
using Portfolio.Entities;

namespace Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MessageController : Controller
    {
        private readonly PortfolioContext _context;

        public MessageController(PortfolioContext context)
        {
            _context = context;
        }

        public IActionResult MessagesList()
        {
            var values = _context.Messages.ToList();
            return View(values);
        }

        public IActionResult CreateMessage()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateMessage(Message message)
        { 
            if (string.IsNullOrEmpty(message.NameSurname) || string.IsNullOrEmpty(message.Email) || string.IsNullOrEmpty(message.Subject) || string.IsNullOrEmpty(message.MessageDetail))
            {
                TempData["Error"] = "Lütfen tüm alanları doldurun.";
                return View(message);
            }
            message.SendDate = DateTime.Now;
            message.IsRead = false;
            _context.Messages.Add(message);
            _context.SaveChanges();
            TempData["Success"] = "Mesaj başarıyla oluşturuldu.";
            return RedirectToAction("MessagesList");
        }

        [HttpGet]
        public IActionResult DetailMessage(int id)
        {
            var message = _context.Messages.Find(id);
            if (message == null)
            {
                TempData["Error"] = "İlgili mesaj veritabanında bulunamadı.";
                return RedirectToAction("MessagesList");
            }

            if (message.IsRead != true)
            {
                message.IsRead = true;
                _context.SaveChanges();
            }
            return View(message);
        }

        [HttpPost]
        public IActionResult UpdateMessage(Message message)
        {
            var existingMessage = _context.Messages.Find(message.MessageId);
            if (existingMessage != null)
            {
                TempData["Success"] = "Mesaj başarıyla güncellendi.";
                existingMessage.NameSurname = message.NameSurname;
                existingMessage.Subject = message.Subject;
                existingMessage.MessageDetail = message.MessageDetail;
                existingMessage.IsRead = message.IsRead;
                _context.SaveChanges();
            }
            else
            {
                TempData["Error"] = "Mesaj bulunamadı.";
                return RedirectToAction("MessagesList");
            }
            return RedirectToAction("MessagesList");
        }

        public IActionResult DeleteMessage(int id)
        {
            var value = _context.Messages.Find(id);
            if (value == null)
            {
                TempData["Error"] = "Mesaj bulunamadı.";
                return RedirectToAction("MessagesList");
            }

            TempData["Success"] = "Mesaj başarıyla silindi.";
            _context.Messages.Remove(value);
            _context.SaveChanges();
            return RedirectToAction("MessagesList");
        }
    }
}
