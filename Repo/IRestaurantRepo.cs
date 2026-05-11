using MVC.Models;

namespace MVC.Repo
{
    public interface IRestaurantRepo
    {
        IEnumerable<Restaurant> GetAll();
        Restaurant GetById(int id);

        void Add(Restaurant restaurant);
        void Update(Restaurant restaurant);

        void SoftDelete(int id);

        void ToggleStatus(int id);

        void Save();
    }
}