using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProjectIdentityEmail.Models
{
    public class ComposeMessageViewModel
    {
        public string ReceiverEmail { get; set; }
        public string Subject { get; set; }
        public string Content { get; set; }
        public int CategoryId { get; set; }
        public List<SelectListItem> Categories { get; set; }
    }
}
