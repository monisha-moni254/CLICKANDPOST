using System.ComponentModel.DataAnnotations;

namespace CLICKANDPOSTWEBAPP.Models
{
    public class RegisterDTO
    {

        [Required]
        public string UserName { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
    }
}
