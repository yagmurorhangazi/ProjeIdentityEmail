using Microsoft.AspNetCore.Mvc;

namespace ProjectIdentityEmail.ViewComponents
{
    public class _BreadCrumbUserLayoutComponentPartial: ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
