namespace MVC.Models
{
    public class Category
    {
        public int Id { get; set; }

        public int RestaurantId { get; set; }

        public string? CategoryName { get; set; }

        public bool IsDeleted { get; set; } = false;
    }
}