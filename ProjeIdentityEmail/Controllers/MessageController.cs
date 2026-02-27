using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Plugins;
using ProjectIdentityEmail.Context;
using ProjectIdentityEmail.Entities;
using ProjectIdentityEmail.Models;

namespace ProjectIdentityEmail.Controllers
{

    public class MessageController : Controller
    {
        private readonly EmailContext _context;
        // 1. Tipi object yerine UserManager<AppUser> yapıyoruz
        private readonly UserManager<AppUser> _userManager;
        private object u;

        // 2. Constructor içine UserManager'ı ekliyoruz
        public MessageController(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [Authorize]
        public async Task<IActionResult> Inbox()
        {
            // Giriş yapan kullanıcıyı güvenli alıyoruz
            var user = await _userManager.FindByNameAsync(User.Identity.Name);

            // Eğer kullanıcı bir şekilde null gelirse (oturum düşerse) login'e at
            if (user == null) return RedirectToAction("UserLogin", "Login");

            var values = await (from m in _context.Messages
                                join u in _context.Users on m.SenderEmail equals u.Email
                                where m.ReceiverEmail == user.Email
                                join c in _context.Categories on m.CategoryId equals c.CategoryId into categoryGroup
                                from category in categoryGroup.DefaultIfEmpty()
                                orderby m.SendDate descending
                                select new MessageWithSenderInfoViewModel
                                {
                                    MessageId = m.MessageId,
                                    Subject = m.Subject,
                                    MessageDetail = m.MessageDetail,
                                    SendDate = m.SendDate,
                                    SenderEmail = m.SenderEmail,
                                    SenderName = u.Name,       // AppUser tablonuzdaki Name
                                    SenderSurname = u.Surname,
                                     CategoryName = category != null ? category.CategoryName : "Kategorisiz"// AppUser tablonuzdaki Surname
                                }).ToListAsync();

            return View(values);
        }
        [Authorize]
        public async Task<IActionResult> Sendbox()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            if (user == null) return RedirectToAction("UserLogin", "Login");

            var values = await (from m in _context.Messages
                                    // Alıcıyı Left Join ile bağla (Alıcı sistemde yoksa bile mesaj gelsin)
                                join u in _context.Users on m.ReceiverEmail equals u.Email into userGroup
                                from receiver in userGroup.DefaultIfEmpty()

                                    // Kategori Left Join
                                join c in _context.Categories on m.CategoryId equals c.CategoryId into categoryGroup
                                from category in categoryGroup.DefaultIfEmpty()

                                where m.SenderEmail == user.Email
                                orderby m.SendDate descending
                                select new MessageWithReceiverInfoViewModel
                                {
                                    MessageId = m.MessageId,
                                    Subject = m.Subject,
                                    MessageDetail = m.MessageDetail,
                                    SendDate = m.SendDate,
                                    ReceiverEmail = m.ReceiverEmail,
                                    // Alıcı sistemde varsa adını yaz, yoksa mail adresini yaz
                                    ReceiverName = receiver != null ? receiver.Name : "Siz",
                                    ReceiverSurname = receiver != null ? receiver.Surname : "",
                                    CategoryName = category != null ? category.CategoryName : "Kategorisiz"
                                }).ToListAsync();

            return View(values);
        }

        public IActionResult MessageDetail(int id)
        {
            var value = _context.Messages
                .FirstOrDefault(x => x.MessageId == id);

            if (value == null)
            {
                return RedirectToAction("Inbox" ,"Message");
            }

            // Eğer mesaj okunmadıysa
            if (value.IsRead == false)
            {
                value.IsRead = true;     // Okundu yap
                _context.SaveChanges();  // DB’ye kaydet
            }

            return View(value);
        }
        [HttpGet]
        public async Task<IActionResult> ComposeMessage()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);

            // Kategorileri Çek
            ViewBag.Categories = await _context.Categories.Select(x => new SelectListItem
            {
                Text = x.CategoryName,
                Value = x.CategoryId.ToString()
            }).ToListAsync();

            // Dinamik Sayıları Hesapla
            ViewBag.InboxCount = await _context.Messages.CountAsync(x => x.ReceiverEmail == user.Email);
            

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ComposeMessage(ProjectIdentityEmail.Entities.Message m)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);

            // .ToLower() ekleyerek kayıt hatasını engelliyoruz
            m.SenderEmail = user.Email.ToLower();
            m.SendDate = DateTime.Now;
            m.IsRead = false;

            _context.Messages.Add(m);
            await _context.SaveChangesAsync();
            return RedirectToAction("Sendbox");
        }
        public IActionResult DeleteMessage(int id)
        {
            var value = _context.Messages.Find(id);
            if (value != null)
            {
                _context.Messages.Remove(value);
                _context.SaveChanges(); // Veritabanından sildik
            }

            // Sildikten sonra sayfada kalma, Giden Kutusu listesine geri dön!
            return RedirectToAction("Sendbox");
        }

    }
}
