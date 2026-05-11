namespace MVC.Models
{
    public class Product
    {
        public int Id { get; set; }

        public int RestaurantId { get; set; }

        public int CategoryId { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public decimal DiscountPrice { get; set; }

        public int PreparationTime { get; set; }

        public string? FoodType { get; set; }

        public string? ProductImages { get; set; }

        public bool IsAvailable { get; set; } = true;

        public bool IsDeleted { get; set; } = false;
    }
}