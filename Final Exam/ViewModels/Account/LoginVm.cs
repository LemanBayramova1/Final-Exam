using System.ComponentModel.DataAnnotations;

namespace Final_Exam.ViewModels.Account
{
    public class LoginVm
    {
        [Required(ErrorMessage ="Email is required")]
        [EmailAddress]
        public string Email { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
