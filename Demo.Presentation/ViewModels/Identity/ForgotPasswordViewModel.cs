using System.ComponentModel.DataAnnotations;

namespace Demo.Presentation.ViewModels.Identity
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage ="Email can not be empty !")]
        public string Email { get; set; }
    }
}
