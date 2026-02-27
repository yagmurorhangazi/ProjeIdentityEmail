using Microsoft.AspNetCore.Mvc;

namespace ProjectIdentityEmail.ViewComponents
{
    public class _HeadUserLayoutComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
