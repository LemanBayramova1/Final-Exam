using System.ComponentModel.DataAnnotations;

namespace Final_Exam.Areas.Admin.ViewModels.Position
{
    public record UpdatePositionVm
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name name is required.")]
        [StringLength(50, ErrorMessage = "Name name cannot exceed 50 characters.")]
        [MinLength(2, ErrorMessage = "Name is at least 2 characters.")]
        public string Name { get; set; }
    }
}
