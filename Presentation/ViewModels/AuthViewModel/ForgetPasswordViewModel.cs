using System.ComponentModel.DataAnnotations;

namespace Presentation.ViewModels.AuthViewModel
{
    public class ForgetPasswordViewModel
    {
        [Required(ErrorMessage = "Email can't be empty!")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = null!;
    }
}
