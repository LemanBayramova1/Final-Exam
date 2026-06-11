using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Final_Exam.Areas.Admin.ViewModels.Member
{
    public record CreateMemberVm 
    {

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50, ErrorMessage = " Name cannot exceed 50 characters.")]
        [MinLength(2, ErrorMessage = " Name is at least 2 characters.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Surname is required.")]
        [StringLength(50, ErrorMessage = " Surname cannot exceed 50 characters.")]
        [MinLength(2, ErrorMessage = " Surnamen is at least 2 characters.")]
        public string Surname { get; set; }
        [Required(ErrorMessage = "Description is required.")]
        [StringLength(50, ErrorMessage = " Description cannot exceed 50 characters.")]
        [MinLength(2, ErrorMessage = " Description is at least 2 characters.")]
        public string Description { get; set; }
        public int PositionId { get; set; }
        public string? ImageUrl { get; set; }
        public IFormFile? ImageFile {  get; set; }

       
    }
}
