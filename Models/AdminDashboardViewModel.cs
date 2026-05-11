namespace MVC.Models
{
    public class AdminDashboardViewModel
    {
        // Cards
        public int TotalRestaurants { get; set; }

        public int RestaurantId { get; set; }

        public int TotalOrders { get; set; }

        public decimal Revenue { get; set; }

        public int TodayOrders { get; set; }

        // Charts
        public List<string> OrderDays { get; set; }

        public List<int> OrderCounts { get; set; }

        public List<string> RevenueMonths { get; set; }

        public List<decimal> RevenueAmounts { get; set; }
    }
}