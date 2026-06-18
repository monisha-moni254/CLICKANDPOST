using System.ComponentModel.DataAnnotations;

namespace CLICKANDPOSTWEBAPP.Models
{
    public class LoginDTO
    {
        [Required]
        public string UserName { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
