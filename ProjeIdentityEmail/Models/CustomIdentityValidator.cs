using Microsoft.AspNetCore.Identity;

namespace ProjectIdentityEmail.Models
{
    public class CustomIdentityValidator : IdentityErrorDescriber
    {
        public override IdentityError PasswordTooShort(int length)
        {
            return new IdentityError
            {
                Code = "ŞifreÇokKısa",
                Description = $"Şifreniz en az {length} karakter olmalıdır."
            };
        }

        public override IdentityError PasswordRequiresLower()
        {


            return new IdentityError()
            {
                Code = "ŞifreKüçükHarfİçermelidir",
                Description = "Şifreniz en az 1 küçük harf içermelidir."
            };

        }

        public override IdentityError PasswordRequiresUpper()
        {


            return new IdentityError()
            {
                Code = "ŞifreBüyükHarfİçermelidir",
                Description = "Şifreniz en az 1 büyük harf içermelidir."
            };

        }

        public override IdentityError PasswordRequiresDigit()
        {
            return new IdentityError()
            {
                Code = "ŞifreRakamİçermelidir",
                Description = "Şifreniz en az 1 rakam içermelidir."
            };  
        }

        public override IdentityError PasswordRequiresNonAlphanumeric()
        {
            return new IdentityError()
            {
                Code = "ŞifreSembolİçermelidir",
                Description = "Şifreniz en az 1 sembol içermelidir."
            };
        }
        public override IdentityError DuplicateUserName(string userName)
        {
            return new IdentityError()
            {
                Code = "KullanıcıAdıZatenVar",
                Description = $"'{userName}' kullanıcı adı zaten var, farklı bir kullanıcı adı deneyin."
            };

        }
      

    }
}
