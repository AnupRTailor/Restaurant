using MVC.Models;
using System.Data;
// using MVC.Data;   

namespace MVC.Repo
{
    public class ProductRepo : IProductRepo
    {
        private readonly AppDbContext _context;

        public ProductRepo(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Product> GetAll(int restaurantId)
        {
            return _context.Products
                .Where(x =>
                    x.RestaurantId == restaurantId &&
                    !x.IsDeleted)
                .ToList();
        }

        public Product GetById(int id)
        {
            return _context.Products
                .FirstOrDefault(x => x.Id == id);
        }

        public void Add(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        public void Update(Product product)
        {
            _context.Products.Update(product);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = _context.Products.Find(id);
            if (data != null)
            {
                data.IsDeleted = true;
                _context.SaveChanges();
            }
        }

        public void ToggleStatus(int id)
        {
            var data = _context.Products.Find(id);

            if (data != null)
            {
                data.IsAvailable = !data.IsAvailable;
                _context.SaveChanges();
            }
        }
    }
}