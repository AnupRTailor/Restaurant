using MVC.Models;

namespace MVC.Repo
{
    public interface IAdminRepo
    {
        int TotalRestaurants();

        int TotalOrders();

        decimal TotalRevenue();

        int TodayOrders();

        List<string> OrderDays();

        List<int> OrderCounts();

        List<string> RevenueMonths();

        List<decimal> RevenueAmounts();
    }
}