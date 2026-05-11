using MVC.Models;

namespace MVC.Repo
{
    public class OrderRepo : IOrderRepo
    {
        private readonly AppDbContext _context;

        public OrderRepo(AppDbContext context)
        {
            _context = context;
        }

        public List<Order> GetAll(int restaurantId)
        {
            return _context.Orders
                .Where(x => x.RestaurantId == restaurantId)
                .ToList();
        }

        public Order GetById(int id)
        {
            return _context.Orders.Find(id);
        }

        public void Add(Order order)
        {
            _context.Orders.Add(order);
        }

        public void Update(Order order)
        {
            _context.Orders.Update(order);
        }

        public void Delete(int id)
        {
            var data = _context.Orders.Find(id);

            if(data != null)
            {
                _context.Orders.Remove(data);
            }
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}