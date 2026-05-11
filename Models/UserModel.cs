namespace MVC.Models
{
    public class UserModel
    {
        public int Id { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string PasswordHash { get; set; }

        public int RestaurantId { get; set; }

        public string Role { get; set; }

        public bool IsActive { get; set; }
    }
}