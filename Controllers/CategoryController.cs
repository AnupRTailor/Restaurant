using Microsoft.AspNetCore.Mvc;
using MVC.Models;
using MVC.Repo;

namespace MVC.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryRepo _repo;

        public CategoryController(ICategoryRepo repo)
        {
            _repo = repo;
        }

        public IActionResult Dashboard()
        {
            int? restaurantId = HttpContext.Session.GetInt32("RestaurantId");

            var data = _repo.GetAll(restaurantId.Value);
            return View(data);
        }

        public IActionResult AddCategory()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddCategory(Category model)
        {
            model.RestaurantId = HttpContext.Session.GetInt32("RestaurantId").Value;
            _repo.Add(model);
            return RedirectToAction("Dashboard");
        }

        public IActionResult Delete(int id)
        {
            _repo.Delete(id);
            return RedirectToAction("Dashboard");
        }
    }
}