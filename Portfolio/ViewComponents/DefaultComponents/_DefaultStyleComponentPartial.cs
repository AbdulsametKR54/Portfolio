using Microsoft.AspNetCore.Mvc;

namespace Portfolio.ViewComponents.DefaultComponents
{
    public class _DefaultStyleComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
