namespace Ecom.Core.Entities
{
    public class BasketItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue)]
        public int Qunatity { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }

    }
}