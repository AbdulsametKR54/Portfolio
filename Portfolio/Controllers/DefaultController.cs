using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Portfolio.Context;

namespace Portfolio.Controllers
{
    public class DefaultController : Controller
    {
        private readonly PortfolioContext _context;
        public DefaultController(PortfolioContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
