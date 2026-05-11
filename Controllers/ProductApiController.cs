using Microsoft.AspNetCore.Mvc;
using MVC.Models;
using MVC.Repo;

// namespace MVC.Controllers.API
// {
    [Route("api/[controller]")]
    [ApiController]
    public class ProductApiController : ControllerBase
    {
        private readonly IProductRepo _repo;

        public ProductApiController(IProductRepo repo)
        {
            _repo = repo;
        }

        // GET ALL PRODUCTS
        [HttpGet]
        public IActionResult GetAll()
        {
            int? restaurantId = HttpContext.Session.GetInt32("RestaurantId");
            var data = _repo.GetAll(restaurantId.Value);

            return Ok(data);
        }

        // ADD PRODUCT
        [HttpPost]
        public IActionResult Add(Product model)
        {
            model.RestaurantId = HttpContext.Session.GetInt32("RestaurantId").Value;
            _repo.Add(model);

            return Ok("Product Added Successfully");
        }

        // UPDATE PRODUCT
        [HttpPut]
        public IActionResult Update(Product model)
        {
            var existing = _repo.GetById(model.Id);

            if (existing == null)
            {
                return NotFound("Product Not Found");
            }

            _repo.Update(model);

            return Ok("Product Updated Successfully");
        }

        // DELETE PRODUCT
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existing = _repo.GetById(id);

            if (existing == null)
            {
                return NotFound("Product Not Found");
            }

            _repo.Delete(id);

            return Ok("Product Deleted Successfully");
        }

        // TOGGLE STATUS
        [HttpPatch("ToggleStatus/{id}")]
        public IActionResult ToggleStatus(int id)
        {
            var existing = _repo.GetById(id);

            if (existing == null)
            {
                return NotFound("Product Not Found");
            }

            _repo.ToggleStatus(id);

            return Ok("Product Status Updated");
        }
    }
// }