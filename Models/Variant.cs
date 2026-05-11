namespace MVC.Models
{
    public class Variant
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public int RestaurantId { get; set; }

        // public int ProductId { get; set; }

        public string? VariantName { get; set; }

        public bool IsDeleted { get; set; } = false;
    }
}