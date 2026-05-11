// using MVC.Data;

namespace MVC.Repo
{
    public class AdminRepo : IAdminRepo
    {
        private readonly AppDbContext _context;

        public AdminRepo(AppDbContext context)
        {
            _context = context;
        }

        public int TotalRestaurants()
        {
            return _context.Restaurants.Count();
        }

        public int TotalOrders()
        {
            return _context.Orders.Count();
        }

        public decimal TotalRevenue()
        {
            return _context.Orders.Sum(x => x.TotalCharge);
        }

        public int TodayOrders()
        {
            return _context.Orders
                .Where(x => x.CreatedAt.Date == DateTime.Today)
                .Count();
        }

        public List<string> OrderDays()
        {
            return _context.Orders
                .GroupBy(x => x.CreatedAt.Date)
                .Select(g => g.Key.ToString("dd MMM"))
                .ToList();
        }

        public List<int> OrderCounts()
        {
            return _context.Orders
                .GroupBy(x => x.CreatedAt.Date)
                .Select(g => g.Count())
                .ToList();
        }

        public List<string> RevenueMonths()
        {
            return _context.Orders
                .GroupBy(x => x.CreatedAt.Month)
                .Select(g =>
                    new DateTime(2025, g.Key, 1)
                    .ToString("MMM"))
                .ToList();
        }

        public List<decimal> RevenueAmounts()
        {
            return _context.Orders
                .GroupBy(x => x.CreatedAt.Month)
                .Select(g => g.Sum(x => x.TotalCharge))
                .ToList();
        }
    }
}