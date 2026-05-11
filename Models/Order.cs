using System.ComponentModel.DataAnnotations;

namespace MVC.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        public int RestaurantId { get; set; }

        [Required]
        public string OrderName { get; set; }

        public decimal OrderPrice { get; set; }

        public decimal TaxCharge { get; set; }

        public decimal DeliveryCharge { get; set; }

        public decimal TotalCharge { get; set; }

        public string OrderStatus { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}