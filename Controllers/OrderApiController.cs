using Microsoft.AspNetCore.Mvc;
using MVC.Repo;

namespace MVC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderApiController : ControllerBase
    {
        private readonly IOrderRepo _repo;

        public OrderApiController(IOrderRepo repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult GetOrders(int restaurantId)
        {
            var data = _repo.GetAll(restaurantId);

            return Ok(data);
        }

        [HttpGet("{id}")]
        public IActionResult GetOrder(int id)
        {
            var data = _repo.GetById(id);

            return Ok(data);
        }
    }
}