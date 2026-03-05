using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Presentation.ViewModels.AuthViewModel
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Username can't be empty")]
        [MaxLength(50)]
        public string UserName { get; set; }
        [Required(ErrorMessage = "First name can't be empty")]
        [MaxLength(50)]
        public string FirstName { get; set; } = null!;
        [Required(ErrorMessage = "Last name can't be empty")]
        [MaxLength(50)]
        public string LastName { get; set; } = null!;
   
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [DataType(DataType.Password)]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; }
        public bool IsAgreed { get; set; }
    }
}
