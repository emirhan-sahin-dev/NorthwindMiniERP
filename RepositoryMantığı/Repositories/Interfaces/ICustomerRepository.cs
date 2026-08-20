using RepositoryMantığı.Models;

namespace RepositoryMantığı.Repositories.Interfaces
{
    public interface ICustomerRepository
    {
        List<Customer> GetAll();

        Customer GetById(string id);

        void Add(Customer customer);

        void Update(Customer customer);

        void Delete(string id);
        List<Customer> Search(string text);
    }
}