using MVC.Models;

namespace MVC.Repo
{
    public interface IVariantRepo
    {
        IEnumerable<Variant> GetAll(int restaurantId);

        Variant GetById(int id);

        void Add(Variant variant);

        void Delete(int id);
    
    }
}