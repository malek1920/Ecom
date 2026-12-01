using System.ComponentModel.DataAnnotations;
using Ecom.Core.Entities.Product;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.DTO
{
    public record ProductDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal NewPrice { get; set; }
        public decimal OldPrice { get; set; }
        public virtual List<PhotoDTO> Photos { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public double rating { get; set; }

    }
    public record PhotoDTO
    {
        public string ImageName { get; set; }
        public int ProductId { get; set; }
    }
    public record AddProductDTO
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Required, MaxLength(2000)]
        public string Description { get; set; }
        [Range(typeof(decimal), "0", "99999999.99", ParseLimitsInInvariantCulture = true)]
        public decimal NewPrice { get; set; }
        [Range(typeof(decimal), "0", "99999999.99", ParseLimitsInInvariantCulture = true)]
        public decimal OldPrice { get; set; }
        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }
        public IFormFileCollection Photo { get; set; }
    }
    public record UpdateProductDTO : AddProductDTO
    {
        public int Id { get; set; }
    }
}
