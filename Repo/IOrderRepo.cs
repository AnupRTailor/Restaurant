using MVC.Models;

namespace MVC.Repo
{
    public interface IOrderRepo
    {
        List<Order> GetAll(int restaurantId);

        Order GetById(int id);

        void Add(Order order);

        void Update(Order order);

        void Delete(int id);

        void Save();
    }
}