using Microsoft.AspNetCore.Mvc;
using MVC.Models;
using MVC.Repo;

// namespace MVC.Controllers.API
// {
    [Route("api/[controller]")]
    [ApiController]
    public class VariantApiController : ControllerBase
    {
        private readonly IVariantRepo _repo;

        public VariantApiController(IVariantRepo repo)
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
        public IActionResult Add(Variant model)
        {
            _repo.Add(model);

            return Ok("Variant Added Successfully");
        }
    }
// }