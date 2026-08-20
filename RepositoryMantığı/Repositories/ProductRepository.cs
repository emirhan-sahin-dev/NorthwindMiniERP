using Microsoft.EntityFrameworkCore;
using RepositoryMantığı.Models;
using RepositoryMantığı.Repositories.Interfaces;



namespace RepositoryMantığı.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly NorthwindContext _context;
        public ProductRepository(NorthwindContext context)
        {
            _context = context;
        }
        public List<Product> GetAll()
        {
            return _context.Products
                .Include(x => x.Category)
                .Include(x => x.Supplier)
                .ToList();
        }
        public Product GetById(int id)
        {
            return _context.Products
                .Include(x => x.Category)
                .Include(x => x.Supplier)
                .FirstOrDefault(x => x.ProductId == id);
        }
        public void Add(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }
        public void Update(Product product)
        {
            _context.Products.Update(product);
            _context.SaveChanges();
        }
        public void Delete(int id)
        {
            var product = _context.Products.Find(id);
            if(product!=null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
        }
        public List<Product> Search(string text)
        {
            return _context.Products
                .Include(x => x.Category)
                .Include(x => x.Supplier)
                .Where(x => x.ProductName.Contains(text))
                .ToList();
                
        }
        public List<Product> GetLastProducts()
        {
            return _context.Products
                .OrderByDescending(x => x.ProductId)
                .Take(5)
                .ToList();
        }
        public List<Product> GetCriticalStockProducts()
        {
            return _context.Products
                .Where(x => x.UnitsInStock < 5)
                .OrderBy(x => x.UnitsInStock)
                .ToList();
        }
        public Product GetMostExpensiveProduct()
        {
            return _context.Products
                .OrderByDescending(x => x.UnitPrice)
                .FirstOrDefault();
        }
        public decimal? GetAveragePrice()
        {
            return _context.Products.Average(x => x.UnitPrice);
        }
        public int GetCriticalStockCount()
        {
            return _context.Products.Count(x => x.UnitsInStock < 5);
        }
        public Product GetMostStockProduct()
        {
            return _context.Products
                .OrderByDescending(x => x.UnitsInStock)
                .FirstOrDefault();
        }
        public short? GetTotalStock()
        {
            return (short?)_context.Products.Sum(x => x.UnitsInStock);
            
        }
        public decimal? GetTotalStockValue()
        {
            return _context.Products.Sum(x => x.UnitPrice * x.UnitsInStock);
        }
        public List<CategoryChartViewModel> GetCategoryProductCounts()
        {
            return _context.Products
                .Include(x => x.Category)
                .GroupBy(x => x.Category.CategoryName)
                .Select(x => new CategoryChartViewModel
                {
                    Category = x.Key,
                    Count = x.Count()
                })
                .ToList();
        }

    }
}
