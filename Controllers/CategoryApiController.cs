using Microsoft.AspNetCore.Mvc;
using MVC.Models;
using MVC.Repo;

// namespace MVC.Controllers
// {
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryApiController : ControllerBase
    {
        private readonly ICategoryRepo _repo;

        public CategoryApiController(ICategoryRepo repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            int? restaurantId = HttpContext.Session.GetInt32("RestaurantId");
            var data = _repo.GetAll(restaurantId.Value);
            return Ok(data);
        }

        [HttpPost]
        public IActionResult Add(Category model)
        {
            model.RestaurantId = HttpContext.Session.GetInt32("RestaurantId").Value;
            _repo.Add(model);

            return Ok("Category Added Successfully");
        }
    }
// }