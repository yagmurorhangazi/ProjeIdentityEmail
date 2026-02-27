using Microsoft.AspNetCore.Mvc;

namespace ProjectIdentityEmail.Controllers
{
    public class UserLayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
