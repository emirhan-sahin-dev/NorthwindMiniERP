using RepositoryMantığı.Models;

namespace RepositoryMantığı.Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        List<Category> GetAll();

        Category GetById(int id);
        void Add(Category category);
        void Update(Category category);
        void Delete(int id);
        List<Category> Search(string text);


    }
}
