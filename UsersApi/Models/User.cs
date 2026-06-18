using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace UsersApi.Models
{
    public class User:IdentityUser
    {
        //[Required]
        //public string UserName { get; set; }
        //[Required]
        //[DataType(DataType.Password)]
        //public string Password { get; set; }
        //[Required]
        //[DataType(DataType.EmailAddress)]
        //public string Email { get; set; }
    }
}
