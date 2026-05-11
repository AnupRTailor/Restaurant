using MVC.Models;

namespace MVC.Repo
{
    public interface IProductRepo
    {
        IEnumerable<Product> GetAll(int restaurantId);

        Product GetById(int id);

        void Add(Product product);

        void Update(Product product);

        void Delete(int id);

        void ToggleStatus(int id);
    }
}