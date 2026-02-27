
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProjectIdentityEmail.Context;
using ProjectIdentityEmail.Entities;
using System.Linq;
using System.Threading.Tasks;

namespace Identitty_EmailNew.ViewComponents
{
    public class _MessageSidebarComponentPartial: ViewComponent
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly EmailContext _context;

        public _MessageSidebarComponentPartial(UserManager<AppUser> userManager, EmailContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);

            if (user != null)
            {
                // Gelen Kutusu: Alıcısı ben olan tüm mesajlar
                // Sadece alıcısı ben olanları say
                var gelenSayisi = _context.Messages.Where(x => x.ReceiverEmail == user.Email).Count();
                ViewBag.InboxCount = gelenSayisi;

                // Giden Kutusu: Göndericisi ben olan tüm mesajlar
                ViewBag.SentCount = _context.Messages
                    .Count(x => x.SenderEmail == user.Email);
            }
            else
            {
                ViewBag.InboxCount = 0;
                ViewBag.SentCount = 0;
            }

            return View();
        }
    }
}