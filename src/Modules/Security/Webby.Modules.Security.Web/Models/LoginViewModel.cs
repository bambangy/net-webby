using System.ComponentModel.DataAnnotations;
using Webby.Modules.Security.Shared;

namespace Webby.Modules.Security.Web.Models
{
    public class LoginViewModel
    {
        [Required]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [MinLength(PasswordPolicy.MinLength)]
        [MaxLength(PasswordPolicy.MaxLength)]
        public string Password { get; set; } = string.Empty;

        public string? ReturnUrl { get; set; }
    }
}
