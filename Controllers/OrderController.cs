using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MVC.Models;
using MVC.Repo;
using MVC.Services;

namespace MVC.Controllers
{
    public class OrderController : Controller
    {
        private readonly IOrderRepo _repo;
        private readonly AppDbContext _context;
        private readonly EmailService _emailService;

        public OrderController(IOrderRepo repo,EmailService emailService,AppDbContext context)
        {
            _repo = repo;
            _emailService = emailService;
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

            var data = _repo.GetAll(restaurantId.Value);

            return View(data);
        }

        [HttpGet]
        public IActionResult AddOrder()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddOrder(Order order)
        {
            int? restaurantId =
                HttpContext.Session.GetInt32("RestaurantId");

            if (restaurantId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            order.TotalCharge =
                order.OrderPrice +
                order.TaxCharge +
                order.DeliveryCharge;

            order.RestaurantId = restaurantId.Value;

            _repo.Add(order);
            _repo.Save();

            var restaurant = _context.Restaurants
                .FirstOrDefault(x =>
                    x.Id == restaurantId.Value);

            if (restaurant != null &&
                    !string.IsNullOrEmpty(restaurant.ContactEmail))
                {
                    string subject = "New Order Created";

                    string body =
                        $"Order Name: {order.OrderName}<br/>" +
                        $"Total Charge: ₹ {order.TotalCharge}<br/>" +
                        $"Status: {order.OrderStatus}";

                    _emailService.SendEmail(
                        restaurant.ContactEmail,
                        subject,
                        body);
                }

            return RedirectToAction("Dashboard", "Order");
        }

        [HttpGet]
        public IActionResult EditOrder(int id)
        {
            var data = _repo.GetById(id);

            if (data == null)
            {
                return NotFound();
            }

            if (data.OrderStatus == "Completed")
            {
                return RedirectToAction("Dashboard", "Order");
            }

            return View(data);
        }

        [HttpPost]
        public IActionResult EditOrder(Order order)
        {
            var oldData = _repo.GetById(order.OrderId);

            if (oldData == null)
            {
                return NotFound();
            }

            if (oldData.OrderStatus == "Completed")
            {
                return RedirectToAction("Dashboard", "Order");
            }

            oldData.OrderName = order.OrderName;
            oldData.OrderPrice = order.OrderPrice;
            oldData.TaxCharge = order.TaxCharge;
            oldData.DeliveryCharge = order.DeliveryCharge;

            oldData.TotalCharge =
                order.OrderPrice +
                order.TaxCharge +
                order.DeliveryCharge;

            _repo.Update(oldData);
            _repo.Save();

            return RedirectToAction("Dashboard", "Order");
        }

        public IActionResult DeleteOrder(int id)
        {
            var data = _repo.GetById(id);

            if (data == null)
            {
                return NotFound();
            }

            if (data.OrderStatus == "Completed")
            {
                return RedirectToAction("Dashboard", "Order");
            }

            _repo.Delete(id);
            _repo.Save();

            return RedirectToAction("Dashboard", "Order");
        }

        public IActionResult ChangeStatus(int id)
        {
            var order = _repo.GetById(id);
            int? restaurantId =
                HttpContext.Session.GetInt32("RestaurantId");

            if (restaurantId == null)
            {
                return RedirectToAction("Login", "Account");
            }
            if (order == null)
            {
                return NotFound();
            }

            if (order.OrderStatus == "Pending")
            {
                order.OrderStatus = "Accepted";
            }
            else if (order.OrderStatus == "Accepted")
            {
                order.OrderStatus = "Preparing";
            }
            else if (order.OrderStatus == "Preparing")
            {
                order.OrderStatus = "Ready";
            }
            else if (order.OrderStatus == "Ready")
            {
                order.OrderStatus = "Completed";
            }

            _repo.Update(order);
            _repo.Save();

             var restaurant = _context.Restaurants
                .FirstOrDefault(x =>
                    x.Id == restaurantId.Value);

                if (restaurant != null &&
                        !string.IsNullOrEmpty(restaurant.ContactEmail))
                    {
                        string subject = "Order Status Updated";

                        string body =
                            $"Order Name: {order.OrderName}<br/>" +
                            $"Total Charge: ₹ {order.TotalCharge}<br/>" +
                            $"Status: {order.OrderStatus}";

                        _emailService.SendEmail(
                            restaurant.ContactEmail,
                            subject,
                            body);
                    }

            return RedirectToAction("Dashboard", "Order");
        }
    }
}