using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace CLICKANDPOSTWEBAPP.Models
{
    public class User
    {
        [Required]
        public string UserName { get; set; }
        //[Required]
        //[DataType(DataType.Password)]
        //public string Password { get; set; }
        //[Required]
        //[DataType(DataType.EmailAddress)]
        //public string Email { get; set; }
    }
}
