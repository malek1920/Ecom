using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Entities
{
    public class CustomerBasket
    {
        public CustomerBasket()
        {

        }
        public CustomerBasket(string id)
        {
            Id = id;
        }
        [System.ComponentModel.DataAnnotations.Required]
        public string Id { get; set; } //key

        public string PaymentIntentId { get; set; }
        public string ClientSecret { get; set; }
        [System.ComponentModel.DataAnnotations.Required]
        public List<BasketItem> basketItems { get; set; } = new List<BasketItem>(); //value
    }
}
