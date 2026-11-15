using Microsoft.AspNetCore.Mvc;
using Portfolio.Context;

namespace Portfolio.ViewComponents.DefaultComponents
{
    public class _DefaultEducationComponentPartial:ViewComponent
    {
        private readonly PortfolioContext _context;
        public _DefaultEducationComponentPartial(PortfolioContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            var education = _context.Educations.Where(e=>e.IsActive).ToList();
            return View(education);
        }
    }
}
