using Microsoft.AspNetCore.Mvc;
using ProjectIdentityEmail.Context;

namespace ProjectIdentityEmail.Controllers
{
    public class ActivationController : Controller
    {
        private readonly EmailContext _context;

        public ActivationController(EmailContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult UserActivation()
        {
            var email = TempData["EmailMove"];
            TempData["Test1"] = email;


            return View();
        }
        [HttpPost]
        
        public IActionResult UserActivation(int userCodeParameter)
        {
            string email = TempData["Test1"].ToString();
            var code = _context.Users.Where(x => x.Email == email).Select(y => y.ActivationCode).FirstOrDefault();
             
            if (code == userCodeParameter)
            {
               var values = _context.Users.Where(x => x.Email == email).FirstOrDefault();
                values.EmailConfirmed = true;
           
                _context.SaveChanges();
                return RedirectToAction("UserLogin", "Login");

            }

           return View();
        }
    }
}
