using MVC.Models;

namespace MVC.Repo
{
    public class VariantRepo : IVariantRepo
    {
        private readonly AppDbContext _context;

        public VariantRepo(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL VARIANTS
        public IEnumerable<Variant> GetAll(int restaurantId)
        {
            return _context.Variants
                .Where(x =>
                    x.RestaurantId == restaurantId &&
                    !x.IsDeleted)
                .ToList();
        }

        // GET BY ID
        public Variant GetById(int id)
        {
            return _context.Variants.Find(id);
        }

        // ADD VARIANT
        public void Add(Variant variant)
        {
            _context.Variants.Add(variant);

            _context.SaveChanges();
        }

        // DELETE VARIANT
        public void Delete(int id)
        {
            var data = _context.Variants.Find(id);

            if (data != null)
            {
                data.IsDeleted = true;

                _context.SaveChanges();
            }
        }
    }
}