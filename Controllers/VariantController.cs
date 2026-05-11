using Microsoft.AspNetCore.Mvc;
using MVC.Models;
using MVC.Repo;

namespace MVC.Controllers
{
    public class VariantController : Controller
    {
        private readonly IVariantRepo _repo;

        public VariantController(IVariantRepo repo)
        {
            _repo = repo;
        }

        // DASHBOARD
        public IActionResult Dashboard()
        {
            int? restaurantId = HttpContext.Session.GetInt32("RestaurantId");

            if (restaurantId == null)
            {
                return RedirectToAction("Login","Account");
            }

            var data = _repo.GetAll(restaurantId.Value);

            return View(data);
        }

        // ADD PAGE
        public IActionResult AddVariant()
        {
            return View();
        }

        // ADD POST
        [HttpPost]
        public IActionResult AddVariant(Variant model)
        {
            // SAVE RESTAURANT ID
            model.RestaurantId =
                HttpContext.Session
                .GetInt32("RestaurantId").Value;

            _repo.Add(model);

            return RedirectToAction(
                "Dashboard");
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            _repo.Delete(id);

            return RedirectToAction(
                "Dashboard");
        }
    }
}