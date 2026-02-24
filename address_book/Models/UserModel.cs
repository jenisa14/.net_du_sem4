using System.ComponentModel.DataAnnotations;

namespace address_book.Models
{
    public class UserModel
    {
        //[Required(ErrorMessage = "Please enter your name.")]
        public string UserName { get; set; }
        public int UserID { get; set; }

        //[Required(ErrorMessage = "Please enter your email address.")]
        //[EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string EmailID { get; set; }

        //[Required(ErrorMessage = "Please choose a username.")]
        public string Username { get; set; }

        //[Required(ErrorMessage = "Please enter your password.")]
        public string Password { get; set; }

        //[Range(typeof(bool), "true", "true", ErrorMessage = "You must agree to the terms.")]
        public bool TermsAccepted { get; set; }


    }
}
