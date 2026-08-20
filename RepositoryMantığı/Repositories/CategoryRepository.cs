using RepositoryMantığı.Models;
using RepositoryMantığı.Repositories.Interfaces;


namespace RepositoryMantığı.Repositories
{
    public class CategoryRepository:ICategoryRepository
    {
        private readonly NorthwindContext _context;
        public CategoryRepository (NorthwindContext context)
        {
            _context = context;
        }
        public List<Category> GetAll()
        {
            return _context.Categories.ToList();
        }

        public Category GetById(int id)
        {
            return _context.Categories.Find(id);
        }
        public void Add(Category category)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();
        }
        public void Update(Category category)
        {
            _context.Categories.Update(category);
            _context.SaveChanges();

        }
        public void Delete(int id)
        {
            var value = _context.Categories.Find(id);
            if(value!=null)
            {
                _context.Categories.Find(id);
                _context.SaveChanges();
            }
        }
        public List<Category> Search(string text)
        {
            return _context.Categories
                .Where(x => x.CategoryName.Contains(text))
                .ToList();
        }
    }
}
