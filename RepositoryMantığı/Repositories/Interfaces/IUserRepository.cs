using RepositoryMantığı.Models;

namespace RepositoryMantığı.Repositories.Interfaces
{
    public interface IUserRepository
    {
        User Login(string username, string password);
    }
}