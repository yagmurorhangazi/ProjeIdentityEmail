using Microsoft.AspNetCore.Mvc;

namespace ProjectIdentityEmail.Controllers
{
    public class ErrorPageController : Controller
    {
        public IActionResult page404()
        {
            return View();
        }
    }
}
