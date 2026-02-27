using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyModel.Resolution;
using ProjectIdentityEmail.Context;
using ProjectIdentityEmail.Entities;
using ProjectIdentityEmail.Models;

namespace ProjeIdentityEmail
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<EmailContext>();
            builder.Services.AddIdentity<AppUser, IdentityRole>().AddEntityFrameworkStores<EmailContext>().AddErrorDescriber<CustomIdentityValidator>().AddDefaultTokenProviders(); ;
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Login/UserLogin";
            });
            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication(); // "Sen kimsin?" (Kimlik doðrulama)
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
