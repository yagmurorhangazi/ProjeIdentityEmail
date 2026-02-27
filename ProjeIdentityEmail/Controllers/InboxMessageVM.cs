using ProjectIdentityEmail.Entities;

namespace ProjectIdentityEmail.Controllers
{
    internal class InboxMessageVM
    {
        public int MessageId { get; set; }
        public string Subject { get; set; }
        public string SenderEmail { get; set; }
        public string MessageDetail { get; set; }
        public DateTime DateTime { get; set; }
        public Category CategoryName { get; set; }
        public string SenderName { get; set; }
        public string SenderImageUrl { get; set; }
    }
}