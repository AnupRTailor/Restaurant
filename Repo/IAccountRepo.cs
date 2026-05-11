using MVC.Models;

namespace MVC.Repo
{
    public interface IAccountRepo
    {
        UserModel ValidateUser(LoginModel model);

    }
}