using MVC.Models;

namespace MVC.Repo
{
    public interface ICategoryRepo
    {
        IEnumerable<Category> GetAll(int restaurantId);

        void Add(Category category);

        void Delete(int id);
    }
}