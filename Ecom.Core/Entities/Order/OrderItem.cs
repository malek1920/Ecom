namespace Ecom.Core.Entities.Order
{
    public class OrderItem : BaseEntity<int>
    {
        public OrderItem()
        {

        }
        public OrderItem(int productItemId, string mainImage, string productName, decimal price, int quntity)
        {
            ProductItemId = productItemId;
            MainImage = mainImage;
            ProductName = productName;
            Price = price;
            Quntity = quntity;
        }

        public static OrderItem FromProduct(Ecom.Core.Entities.Product.Product product, int quantity)
        {
            if (product == null) throw new OrderValidationException("Un article du panier n’est plus disponible.");
            if (quantity < 1) throw new OrderValidationException("La quantité doit être positive.");
            var photo = product.Photos?.OrderBy(p => p.Id).FirstOrDefault()?.ImageName ?? "";
            return new OrderItem(product.Id, photo, product.Name, product.NewPrice, quantity);
        }

        public int ProductItemId { get; set; }
        public string MainImage { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quntity { get; set; }

    }
}