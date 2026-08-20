using Microsoft.EntityFrameworkCore;
using RepositoryMantığı.Models;
using RepositoryMantığı.Repositories.Interfaces;

namespace RepositoryMantığı.Repositories
{
    public class UserRepository:IUserRepository
    {
        private readonly NorthwindContext _context;
        public UserRepository(NorthwindContext context)
        {
            _context = context;
        }
        public User Login(string username, string password)
        {
            return _context.Users.FirstOrDefault(x =>
                x.Username == username &&
                x.Password == password);
        }
    }
}
