using Dapper;

using MySql.Data.MySqlClient;

using MVC.Models;

using System.Data;

namespace MVC.Repo
{
    public class AccountRepo : IAccountRepo
    {
        private readonly IConfiguration _configuration;

        public AccountRepo(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private IDbConnection Connection
        {
            get
            {
                return new MySqlConnection(_configuration.GetConnectionString("DefaultConnection")
                );
            }
        }


        public UserModel ValidateUser(LoginModel model)
        {
            using (IDbConnection db = Connection)
            {
                string query = "SELECT * FROM Users WHERE Email=@Email AND IsActive=1";

                var user =
                    db.QueryFirstOrDefault<UserModel>(query,
                        new
                        {
                            Email = model.Email
                        }
                    );

                if (user == null)
                {
                    return null;
                }

                bool checkPassword =
                    BCrypt.Net.BCrypt.Verify(
                        model.Password,
                        user.PasswordHash
                    );

                if (!checkPassword)
                {
                    return null;
                }

                return user;
            }
        }
    }
}