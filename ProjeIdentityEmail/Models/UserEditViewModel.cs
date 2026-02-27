namespace ProjectIdentityEmail.Models
{
    public class UserEditViewModel
    {

        public string Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string City { get; set; }
        public string PhoneNumber { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string ImageUrl { get; set; } // Veritabanındaki yol
        public IFormFile Image { get; set; }
    }
}
