using Microsoft.AspNetCore.Mvc;

using MVC.Models;

using MVC.Repo;

namespace MVC.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthApiController : ControllerBase
    {
        private readonly IAccountRepo _repo;

        public AuthApiController(
            IAccountRepo repo
        )
        {
            _repo = repo;
        }

        [HttpPost("login")]
        public IActionResult Login(
            [FromBody] LoginModel model
        )
        {
            var user =
                _repo.ValidateUser(model);

            if (user == null)
            {
                return Unauthorized(
                    new
                    {
                        message =
                            "Invalid Email or Password"
                    }
                );
            }

            return Ok(
                new
                {
                    message = "Login Success",
                    user.FullName,
                    user.Email,
                    user.Role
                }
            );
        }
    }
}