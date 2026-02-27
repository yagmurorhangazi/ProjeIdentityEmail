using Microsoft.AspNetCore.Mvc;

namespace ProjectIdentityEmail.ViewComponents
{
    public class _FooterUserLayoutComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
