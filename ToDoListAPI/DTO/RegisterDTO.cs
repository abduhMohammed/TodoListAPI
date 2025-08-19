using System.ComponentModel.DataAnnotations;

namespace ToDoListAPI.DTO
{
    public class RegisterDTO
    {
        [Required]
        [Display(Name = "User Name")]
        public string UserName { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        public string Email { get; set; }
    }
}
