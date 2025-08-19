using System.ComponentModel.DataAnnotations;

namespace ToDoListAPI.DTO
{
    public class ChangePasswordDTO
    {
        [Required]
        [Display(Name = "Old Password")]
        public string? OldPassword { get; set; }

        [Required]
        [Display(Name = "New Password")]
        public string? NewPassword { get; set; }
    }
}
