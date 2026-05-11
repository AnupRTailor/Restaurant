using Microsoft.AspNetCore.Mvc;
using MVC.Models;
using MVC.Services;
using MVC.Repo;
namespace MVC.Controllers
{
    public class RestaurantController : Controller
    {
        private readonly IRestaurantRepo _repo;

        private readonly EmailService _emailService;


        public RestaurantController(IRestaurantRepo repo,EmailService emailService)
        {
            _repo = repo;
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult Dashboard()
        {
            string userName = HttpContext.Session.GetString( "UserName");

        if (HttpContext.Session.GetString("UserName") == null)
        {
            return RedirectToAction("Login", "Account");
        }

        ViewBag.UserName = userName;
        var data = _repo.GetAll();
        return View(data);
        }

        public IActionResult AddRestaurant()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddRestaurant(Restaurant model, IFormFile LogoFile, IFormFile BannerFile)
        {
            string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            if (LogoFile != null)
            {
                string logoName = Guid.NewGuid() + Path.GetExtension(LogoFile.FileName);
                string logoPath = Path.Combine(uploadsFolder, logoName);

                using (var stream = new FileStream(logoPath, FileMode.Create))
                {
                    LogoFile.CopyTo(stream);
                }

                model.RestaurantLogo = "/images/" + logoName;
            }

            if (BannerFile != null)
            {
                string bannerName = Guid.NewGuid() + Path.GetExtension(BannerFile.FileName);
                string bannerPath = Path.Combine(uploadsFolder, bannerName);

                using (var stream = new FileStream(bannerPath, FileMode.Create))
                {
                    BannerFile.CopyTo(stream);
                }

                model.BannerImage = "/images/" + bannerName;
            }

            _repo.Add(model);
            _repo.Save();
             string subject = "Restaurant Registration Successful";

            string body =
                $"Hello {model.RestaurantName}, <br/><br/>" +
                $"Your restaurant has been added successfully.";

            _emailService.SendEmail( model.ContactEmail,subject,body);

            return RedirectToAction("Dashboard","Restaurant");
        }

        public IActionResult EditRestaurant(int id)
        {
            var data = _repo.GetById(id);
            if(data == null)
            {
                return RedirectToAction("Dashboard","Restaurant");
            }
            return View(data);
        }

        [HttpPost]
        public IActionResult EditRestaurant(Restaurant model, IFormFile LogoFile, IFormFile BannerFile)
        {
            string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot/images");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);


            if (LogoFile != null)
            {
                string logoName = Guid.NewGuid() +
                                Path.GetExtension(LogoFile.FileName);

                string logoPath = Path.Combine(uploadsFolder, logoName);

                using (var stream = new FileStream(logoPath, FileMode.Create))
                {
                    LogoFile.CopyTo(stream);
                }

                model.RestaurantLogo = logoName;
            }

            if (BannerFile != null)
            {
                string bannerName = Guid.NewGuid() +
                                    Path.GetExtension(BannerFile.FileName);

                string bannerPath = Path.Combine(uploadsFolder, bannerName);

                using (var stream = new FileStream(bannerPath, FileMode.Create))
                {
                    BannerFile.CopyTo(stream);
                }

                model.BannerImage = bannerName;
            }

            _repo.Update(model);

            return RedirectToAction("Dashboard","Restaurant");
        }

        public IActionResult Delete(int id)
        {
            var data = _repo.GetById(id);
            if (data == null)
            {
                return NotFound();
            }
            _repo.SoftDelete(id);
            _repo.Save();
            return RedirectToAction("Dashboard","Restaurant");
        }

        public IActionResult ToggleStatus(int id)
        {
            _repo.ToggleStatus(id);
            return RedirectToAction("Dashboard","Restaurant");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login","Account");
        }
    }
}