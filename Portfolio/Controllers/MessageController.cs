using Microsoft.AspNetCore.Mvc;
using Portfolio.Context;
using Portfolio.Entities;
using System.Net.Mail;

namespace Portfolio.Controllers
{
    public class MessageController : Controller
    {
        private readonly PortfolioContext _context;

        public MessageController(PortfolioContext context)
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateMessage([FromForm] Message message)
        {
            if (string.IsNullOrWhiteSpace(message.NameSurname) ||
                string.IsNullOrWhiteSpace(message.Email) ||
                string.IsNullOrWhiteSpace(message.Subject) ||
                string.IsNullOrWhiteSpace(message.MessageDetail))
            {
                return Json(new { success = false, message = "Lütfen tüm zorunlu alanları doldurun." });
            }

            if (!IsValidEmail(message.Email))
            {
                return Json(new { success = false, message = "Lütfen geçerli bir e-posta adresi giriniz (Örn: isim@domain.com)." });
            }
            try
            {
                message.SendDate = DateTime.Now;
                message.IsRead = false;

                _context.Messages.Add(message);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Mesajınız başarıyla iletildi!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Mesaj gönderilirken bir hata oluştu: " + ex.Message });
            }
        }

        private bool IsValidEmail(string email)
        {
            var trimmedEmail = email.Trim();
            if (trimmedEmail.EndsWith("."))
            {
                return false;
            }
            try
            {
                var addr = new MailAddress(email);
                return addr.Address == trimmedEmail && trimmedEmail.Contains('.');
            }
            catch
            {
                return false;
            }
        }
    }
}