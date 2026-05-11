using System.Data;   
using MVC.Models;    

namespace MVC.Repo
{
    public class RestaurantRepo : IRestaurantRepo
    {
        private readonly AppDbContext _context;

        public RestaurantRepo(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Restaurant> GetAll()
        {
            return _context.Restaurants
                .Where(r => !r.IsDeleted)
                .ToList();
        }

        public Restaurant GetById(int id)
        {
            return _context.Restaurants.Find(id);
        }

        public void Add(Restaurant restaurant)
        {
            _context.Restaurants.Add(restaurant);
            _context.SaveChanges();
        }

        public void Update(Restaurant restaurant)
        {
            _context.Restaurants.Update(restaurant);
            _context.SaveChanges();
        }

        public void SoftDelete(int id)
        {
            var data = _context.Restaurants.Find(id);
            if (data != null)
            {
                data.IsDeleted = true;
                _context.SaveChanges();
            }
        }

        public void ToggleStatus(int id)
        {
            var data = _context.Restaurants.Find(id);
            if (data != null)
            {
                data.IsActive = !data.IsActive;
                _context.SaveChanges();
            }
        }
        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
