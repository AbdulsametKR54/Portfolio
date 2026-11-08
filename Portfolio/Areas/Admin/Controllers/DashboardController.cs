using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolio.Context;

namespace Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        private readonly PortfolioContext _context;
        public DashboardController(PortfolioContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            // Sayıları doğrudan int olarak alıyoruz:
            ViewBag.messagesCount = await _context.Messages.CountAsync();
            ViewBag.unreadMessages = await _context.Messages.CountAsync(m => !m.IsRead);
            ViewBag.readMessages = await _context.Messages.CountAsync(m => m.IsRead);

            // Tabloda son mesajları listelemek istiyorsanız listeyi ayrıca gönderin:
            ViewBag.recentMessages = await _context.Messages
                .OrderByDescending(m => m.SendDate) // ya da MessageId
                .Take(5)
                .ToListAsync();

            // Aktif proje sayısını da karta bağlamak isterseniz:
            ViewBag.projectsCount = await _context.Projects.CountAsync();

            var values = await _context.Messages.OrderByDescending(c=>c.SendDate).Take(5).ToListAsync();
            return View(values);
        }
    }
}
