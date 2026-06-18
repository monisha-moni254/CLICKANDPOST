using System.ComponentModel.DataAnnotations;

namespace UsersApi.Models
{
    public class LoginDTO
    {
        [Required]
        public string UserName { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
