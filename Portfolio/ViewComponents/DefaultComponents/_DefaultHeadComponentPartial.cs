using Microsoft.AspNetCore.Mvc;

namespace Portfolio.ViewComponents.DefaultComponents
{
    public class _DefaultHeadComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
