using Microsoft.AspNetCore.Mvc;
using MVC.Repo;

[Route("api/[controller]")]
[ApiController]
public class RestaurantApiController : ControllerBase
{
    private readonly IRestaurantRepo _repo;

    public RestaurantApiController(IRestaurantRepo repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_repo.GetAll());
    }

    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        return Ok(_repo.GetById(id));
    }

    [HttpPost]
    public IActionResult Add(Restaurant model)
    {
        _repo.Add(model);
        return Ok("Added Successfully");
    }

    [HttpPut]
    public IActionResult Update(Restaurant model)
    {
        _repo.Update(model);
        return Ok("Updated Successfully");
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _repo.SoftDelete(id);
        return Ok("Deleted Successfully");
    }

    [HttpPatch("toggle/{id}")]
    public IActionResult Toggle(int id)
    {
        _repo.ToggleStatus(id);
        return Ok("Status Updated");
    }
}