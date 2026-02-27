
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProjectIdentityEmail.Entities;
using ProjectIdentityEmail.Models;

public class ProfileController : Controller
{
    private readonly UserManager<AppUser> _userManager;

    public ProfileController(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> EditProfile()
    {
        // ÖNEMLİ: İlk kullanıcıyı değil, giriş yapan kullanıcıyı almalısın!
        var user = await _userManager.FindByNameAsync(User.Identity.Name);

        if (user == null) return NotFound();

        var model = new UserEditViewModel
        {
            Id = user.Id,
            Name = user.Name,
            Surname = user.Surname, // Buradaki 'Surname' senin Entity'nde 'SurName' olabilir, kontrol et!
            City = user.City,
            PhoneNumber = user.PhoneNumber,
            UserName = user.UserName,
            Email = user.Email,
            ImageUrl = user.ImageUrl
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProfile(UserEditViewModel model)
    {
        var user = await _userManager.FindByIdAsync(model.Id);
        if (user == null) return NotFound();

        // FOTOĞRAF YÜKLEME MANTIĞI
        if (model.Image != null) // Eğer yeni bir dosya seçildiyse
        {
            var resource = Directory.GetCurrentDirectory();
            var extension = Path.GetExtension(model.Image.FileName);
            var imagename = Guid.NewGuid() + extension;
            var savepath = resource + "/wwwroot/images/" + imagename;
            var stream = new FileStream(savepath, FileMode.Create);
            await model.Image.CopyToAsync(stream);
            user.ImageUrl = imagename; // Veritabanına yeni resim adını yaz
        }

        // DİĞER VERİLERİ GÜNCELLE
        user.Name = model.Name;
        user.Surname = model.Surname;
        user.City = model.City;
        user.PhoneNumber = model.PhoneNumber;
        user.Email = model.Email;
        user.UserName = model.UserName;

        if (!string.IsNullOrEmpty(model.Password))
        {
            var passwordHasher = new PasswordHasher<AppUser>();
            user.PasswordHash = passwordHasher.HashPassword(user, model.Password);
        }

        var result = await _userManager.UpdateAsync(user);

        if (result.Succeeded)
        {
            return RedirectToAction("Index", "Dashboard"); // Güncelleme sonrası yönlendir
        }

        return View(model);
    }
}