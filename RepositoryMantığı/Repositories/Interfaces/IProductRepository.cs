using RepositoryMantığı.Models;


namespace RepositoryMantığı.Repositories.Interfaces
{
    public interface IProductRepository
    {
        List<Product> GetAll();
        Product GetById(int id);
        void Add(Product product);
        void Update(Product product);
        void Delete(int id);
        List<Product> Search(string text);
        List<Product> GetLastProducts();
        List<Product> GetCriticalStockProducts();
        Product GetMostExpensiveProduct();
        decimal? GetAveragePrice();
        int GetCriticalStockCount();
        Product GetMostStockProduct();
        short? GetTotalStock();
        decimal? GetTotalStockValue();
        List<CategoryChartViewModel> GetCategoryProductCounts();

    }
}
