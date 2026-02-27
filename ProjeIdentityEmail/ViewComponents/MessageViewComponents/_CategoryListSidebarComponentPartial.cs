using Microsoft.AspNetCore.Mvc;
using ProjectIdentityEmail.Context;

namespace ProjectIdentityEmail.ViewComponents.MessageViewComponents
{
    public class _CategoryListSidebarComponentPartial:ViewComponent
    {
        private readonly EmailContext _context;

        public _CategoryListSidebarComponentPartial(EmailContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var values = _context.Categories.ToList();
            return View(values);
        }
    }
}
