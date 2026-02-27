
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProjectIdentityEmail.Entities;

namespace Identitty_EmailNew.ViewComponents
{
    public class _NavbarUserInformationComponentPartial : ViewComponent
    {
        private readonly UserManager<AppUser> _userManager;

        public _NavbarUserInformationComponentPartial(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Giriş yapan kullanıcının verilerini SQL'den tam nesne olarak çekiyoruz
            var user = await _userManager.FindByNameAsync(User.Identity.Name);

            if (user != null)
            {
                // Bilgileri View tarafında kullanmak için ViewBag'e aktarıyoruz
                ViewBag.Name = user.Name + " " + user.UserName;
                ViewBag.Email = user.Email;

                // Resim kontrolü: Eğer veritabanında resim yoksa varsayılan resmi göster
                ViewBag.UserImage = string.IsNullOrEmpty(user.ImageUrl)
                                    ? "/mendy-admin/package/assets/images/users/1.jpg"
                                    : "/images/" + user.ImageUrl;
            }

            return View();
        }
    }
}