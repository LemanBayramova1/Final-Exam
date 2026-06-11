using System.ComponentModel.DataAnnotations;

namespace Final_Exam.ViewModels.Account
{
    public class RegisterVm
    {
        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50, ErrorMessage = " Username cannot exceed 50 characters.")]
        [MinLength(2, ErrorMessage = " Surnamen is at least 2 characters.")]
        public string Username { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50, ErrorMessage = " Name cannot exceed 50 characters.")]
        [MinLength(2, ErrorMessage = " Name is at least 2 characters.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Surname is required.")]
        [StringLength(50, ErrorMessage = " Surname cannot exceed 50 characters.")]
        [MinLength(2, ErrorMessage = " Surnamen is at least 2 characters.")]
        public string Surname { get; set; }
        [Required(ErrorMessage = "Email is required.")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; }
        [Required(ErrorMessage = "ConfirmPassword is required.")]
        [Compare("Password",ErrorMessage ="Passwor is invalid")]
        public string ConfirmPassword { get; set; }
    }
}
