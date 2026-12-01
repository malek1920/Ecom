using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.DTO
{
    public record CategoryDTO
    ([Required, MaxLength(30)] string Name, [Required] string Description);
    public record UpdateCategoryDTO([Required, MaxLength(30)] string Name, [Required] string Description, int id);
}
