using Microsoft.AspNetCore.Mvc;
using MVC.Models;
using MVC.Repo;

namespace MVC.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepo _repo;

        public ProductController(IProductRepo repo)
        {
            _repo = repo;
        }

        public IActionResult Dashboard()
        {
            ViewBag.FullName = HttpContext.Session.GetString("UserName");
            int? restaurantId = HttpContext.Session.GetInt32("RestaurantId");

            if (restaurantId == null)
            {
                return RedirectToAction("Login","Account");
            }

            var data = _repo.GetAll(restaurantId.Value);
            return View(data);
        }


        public IActionResult AddProduct()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddProduct(Product model,List<IFormFile> ImageFiles)
        {
            string folder = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot/images");

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            List<string> images = new List<string>();

            foreach (var file in ImageFiles)
            {
                string fileName =
                    Guid.NewGuid() +
                    Path.GetExtension(file.FileName);

                string path =
                    Path.Combine(folder, fileName);

                using (var stream =
                       new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                images.Add("/images/" + fileName);
            }

            model.ProductImages = string.Join(",", images);
            model.RestaurantId = HttpContext.Session.GetInt32("RestaurantId").Value;
            _repo.Add(model);

            return RedirectToAction("Dashboard","Product");
        }

        [HttpGet]
        public IActionResult EditProduct(int id)
        {
            var data = _repo.GetById(id);
            if(data == null)
                {
                    return RedirectToAction("Dashboard");
                }
            return View(data);
        }

        [HttpPost]
        public IActionResult EditProduct(Product model, IFormFile ImageFile)
        {
            string uploadsFolder =
                Path.Combine(Directory.GetCurrentDirectory(),"wwwroot/images");

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            if (ImageFile != null)
            {
                string fileName =
                    Guid.NewGuid().ToString()
                    + Path.GetExtension(ImageFile.FileName);

                string filePath =
                    Path.Combine(
                        uploadsFolder,
                        fileName);

                using (var stream =
                    new FileStream(filePath, FileMode.Create))
                {
                    ImageFile.CopyTo(stream);
                }

                model.ProductImages =
                    "/images/" + fileName;
            }

            _repo.Update(model);
            return RedirectToAction("Dashboard");
        }

        public IActionResult Delete(int id)
        {
            _repo.Delete(id);

            return RedirectToAction("Dashboard","Product");
        }

        public IActionResult ToggleStatus(int id)
        {
            _repo.ToggleStatus(id);
            return RedirectToAction("Dashboard","Product");
        }
    }
}