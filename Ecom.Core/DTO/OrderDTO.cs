using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.DTO
{
    public record OrderDTO
    {
        [Range(1, int.MaxValue)]
        public int deliveryMethodId { get; set; }

        [Required, MaxLength(200)]
        public string basketId { get; set; }
        [Required]
        public ShipAddressDTO shipAddress { get; set; }
    }
    public record ShipAddressDTO
    {
        [Required, MaxLength(200)]
        public string FirstName { get; set; }
        [Required, MaxLength(200)]
        public string LastName { get; set; }
        [Required, MaxLength(200)]
        public string City { get; set; }
        [Required, MaxLength(200)]
        public string ZipCode { get; set; }
        [Required, MaxLength(200)]
        public string Street { get; set; }
        [Required, MaxLength(200)]
        public string State { get; set; }
    }
}
