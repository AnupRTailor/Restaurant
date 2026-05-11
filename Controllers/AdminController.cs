using Microsoft.AspNetCore.Mvc;
using MVC.Models;

namespace MVC.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Dashboard()
        {
            int? restaurantId =
                HttpContext.Session.GetInt32("RestaurantId");

            if (restaurantId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.FullName =
                HttpContext.Session.GetString("UserName");

            var model = new AdminDashboardViewModel();

            model.TotalRestaurants =
                _context.Restaurants.Count();

            model.TotalOrders =
                _context.Orders
                .Where(x =>
                    x.RestaurantId == restaurantId.Value)
                .Count();

            model.Revenue =
                _context.Orders
                .Where(x =>
                    x.RestaurantId == restaurantId.Value)
                .Sum(x => (decimal?)x.TotalCharge) ?? 0;

            model.TodayOrders =
                _context.Orders
                .Where(x =>
                    x.RestaurantId == restaurantId.Value &&
                    x.CreatedAt.Date == DateTime.Today)
                .Count();

            var orderData = _context.Orders
                .Where(x =>
                    x.RestaurantId == restaurantId.Value)
                .AsEnumerable()
                .GroupBy(x => x.CreatedAt.Date)
                .Select(g => new
                {
                    Day = g.Key,
                    Count = g.Count()
                })
                .OrderBy(x => x.Day)
                .ToList();

            model.OrderDays =
                orderData
                .Select(x =>
                    x.Day.ToString("dd MMM"))
                .ToList();

            model.OrderCounts =
                orderData
                .Select(x => x.Count)
                .ToList();

            // ==========================
            // Revenue By Month Chart
            // ==========================

            var revenueData = _context.Orders
                .Where(x =>
                    x.RestaurantId == restaurantId.Value)
                .AsEnumerable()
                .GroupBy(x => x.CreatedAt.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    Revenue = g.Sum(x => x.TotalCharge)
                })
                .OrderBy(x => x.Month)
                .ToList();

            model.RevenueMonths =
                revenueData
                .Select(x =>
                    new DateTime(2025, x.Month, 1)
                    .ToString("MMM"))
                .ToList();

            model.RevenueAmounts =
                revenueData
                .Select(x => x.Revenue)
                .ToList();

            return View(model);
        }

        public IActionResult Dashboard1()
        {
            var model = new AdminDashboardViewModel();

            // =========================
            // Dashboard Cards
            // =========================

            model.TotalRestaurants =
                _context.Restaurants.Count();

            model.TotalOrders =
                _context.Orders.Count();

            model.Revenue =
                _context.Orders.Sum(x => x.TotalCharge);

            model.TodayOrders =
                _context.Orders
                .Where(x => x.CreatedAt.Date == DateTime.Today)
                .Count();

            // =========================
            // Orders By Day Chart
            // =========================

            var orderData = _context.Orders
                .AsEnumerable()
                .GroupBy(x => x.CreatedAt.Date)
                .Select(g => new
                {
                    Day = g.Key,
                    Count = g.Count()
                })
                .OrderBy(x => x.Day)
                .ToList();

            model.OrderDays =
                orderData
                .Select(x => x.Day.ToString("dd MMM"))
                .ToList();

            model.OrderCounts =
                orderData
                .Select(x => x.Count)
                .ToList();

            // =========================
            // Revenue By Month Chart
            // =========================

            var revenueData = _context.Orders
                .AsEnumerable()
                .GroupBy(x => x.CreatedAt.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    Revenue = g.Sum(x => x.TotalCharge)
                })
                .OrderBy(x => x.Month)
                .ToList();

            model.RevenueMonths =
                revenueData
                .Select(x =>
                    new DateTime(2025, x.Month, 1)
                    .ToString("MMM"))
                .ToList();

            model.RevenueAmounts =
                revenueData
                .Select(x => x.Revenue)
                .ToList();

            return View(model);
        }
    }
}