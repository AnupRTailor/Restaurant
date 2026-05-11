using MVC.Models;
using System.Data;
// using MVC.Data;

namespace MVC.Repo
{
    public class CategoryRepo : ICategoryRepo
    {
        private readonly AppDbContext _context;

        public CategoryRepo(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Category> GetAll(int restaurantId)
        {
            return _context.Categories
                .Where(x =>
                    x.RestaurantId == restaurantId &&
                    !x.IsDeleted)
                .ToList();
        }

        public void Add(Category category)
        {
            _context.Categories.Add(category);

            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = _context.Categories.Find(id);

            if (data != null)
            {
                data.IsDeleted = true;
                _context.SaveChanges();
            }
        }
    }
}