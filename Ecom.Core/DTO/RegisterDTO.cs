using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.DTO
{
    public record LoginDTO
    {
        [Required, EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }
    public record RegisterDTO : LoginDTO
    {
        [Required]
        public string UserName { get; set; }
        [Required]
        public string DisplayName { get; set; }

    }
    public record RestPasswordDTO : LoginDTO
    {
        public string Token { get; set; }
    }
    public record ActiveAccountDTO
    {
        [Required, EmailAddress]
        public string Email { get; set; }
        public string Token { get; set; }
    }
}
