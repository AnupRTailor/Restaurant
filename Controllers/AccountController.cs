using Microsoft.AspNetCore.Mvc;

using MVC.Models;

using MVC.Repo;

namespace MVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountRepo _repo;

        public AccountController(IAccountRepo repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("UserName") != null)
            {
                return RedirectToAction("Dashboard", "Restaurant");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginModel model)
        {
            var user =_repo.ValidateUser(model);

            if (user != null)
            {
                HttpContext.Session.SetString("UserName", user.FullName);
                HttpContext.Session.SetString("UserEmail", user.Email);

                HttpContext.Session.SetInt32("RestaurantId",user.RestaurantId);

                if (user.Email == "superadmin@gmail.com"){
                return RedirectToAction("Dashboard","Restaurant");
                }
                else
                {
                    return RedirectToAction("Dashboard", "Product");
                }
            }

            ViewBag.Message = "Invalid Email or Password";

            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}