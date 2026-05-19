namespace blablablazor.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public decimal? UnitPrice { get; set; }

        public int CategoryId { get; set; }

        public Category? Category { get; set; }
    }
}
