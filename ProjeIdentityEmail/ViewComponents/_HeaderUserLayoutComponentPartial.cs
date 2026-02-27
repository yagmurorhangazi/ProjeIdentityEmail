using Microsoft.AspNetCore.Mvc;

namespace ProjectIdentityEmail.ViewComponents
{
    public class _HeaderUserLayoutComponentPartial: ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
