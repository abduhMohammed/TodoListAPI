using System.ComponentModel.DataAnnotations;

namespace ToDoListAPI.DTO
{
    public class ChangePasswordDTO
    {
        [Required]
        [Display(Name = "Old Password")]
        public string? OldPasswrod { get; set; }

        [Required]
        [Display(Name = "New Password")]
        public string? NewPassword { get; set; }
    }
}
