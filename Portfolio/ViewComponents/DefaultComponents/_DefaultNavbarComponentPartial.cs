using Microsoft.AspNetCore.Mvc;

namespace Portfolio.ViewComponents.DefaultComponents
{
    public class _DefaultNavbarComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
