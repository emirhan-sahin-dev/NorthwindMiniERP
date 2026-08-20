using Microsoft.AspNetCore.Mvc;
using RepositoryMantığı.Repositories.Interfaces;

namespace RepositoryMantığı.Controllers
{
    public class HomeController : BaseController
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ISupplierRepository _supplierRepository;

        public HomeController(
            ICustomerRepository customerRepository,
            IOrderRepository orderRepository,
            IProductRepository productRepository,
            ICategoryRepository categoryRepository,
            ISupplierRepository supplierRepository)
        {
            _customerRepository = customerRepository;
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _supplierRepository = supplierRepository;
        }

        public IActionResult Index()
        {
            ViewBag.CustomerCount = _customerRepository.GetAll().Count;
            ViewBag.OrderCount = _orderRepository.GetAll().Count;
            ViewBag.ProductCount = _productRepository.GetAll().Count;
            ViewBag.CategoryCount = _categoryRepository.GetAll().Count;

            ViewBag.LastProducts = _productRepository.GetLastProducts();
            ViewBag.CriticalStock = _productRepository.GetCriticalStockProducts();
            ViewBag.ExpensiveProduct = _productRepository.GetMostExpensiveProduct();

            ViewBag.SupplierCount = _supplierRepository.GetAll().Count;
            ViewBag.CriticalStockCount = _productRepository.GetCriticalStockCount();
            ViewBag.AveragePrice = _productRepository.GetAveragePrice();

            ViewBag.LastOrders = _orderRepository.GetLastOrders();
            ViewBag.MostStockProduct = _productRepository.GetMostStockProduct();
            ViewBag.TotalStock = _productRepository.GetTotalStock();
            ViewBag.TotalStockValue = _productRepository.GetTotalStockValue();
            ViewBag.CategoryChart = _productRepository.GetCategoryProductCounts();



            return View();
        }
    }
}