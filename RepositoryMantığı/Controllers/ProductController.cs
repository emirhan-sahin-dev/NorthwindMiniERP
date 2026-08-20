using Microsoft.AspNetCore.Mvc;
using RepositoryMantığı.Repositories.Interfaces;
using RepositoryMantığı.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;

namespace RepositoryMantığı.Controllers
{
    [Authorize]
    public class ProductController : BaseController
    {
        private readonly IProductRepository _productRepository;
        private readonly NorthwindContext _context;
        public ProductController(IProductRepository productRepository, NorthwindContext context)
        {
            _productRepository = productRepository;
            _context = context;
        }
        public IActionResult Index(string search)
        {
            var values = string.IsNullOrWhiteSpace(search)
                ? _productRepository.GetAll()
                : _productRepository.Search(search);
            return View(values);
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            var value = _productRepository.GetById(id);

            if (value == null)
                return NotFound();

            return View(value);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(
                _context.Categories,
                "CategoryId",
                "CategoryName");
            ViewBag.Suppliers = new SelectList(
                _context.Suppliers,
                "SupplierId",
                "CompanyName");

            return View();
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Create(Product product)
        {
            _productRepository.Add(product);
            TempData["Success"] = "Ürün Başarıyla Eklendi";
            return RedirectToAction("Index");
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Update(int id)
        {
            var value = _productRepository.GetById(id);
            if (value == null)
                return NotFound();

            ViewBag.Categories = new SelectList(
                _context.Categories,
                "CategoryId",
                "CategoryName",
                value.CategoryId);

            ViewBag.Suppliers = new SelectList(
                _context.Suppliers,
                "SupplierId",
                "CompanyName",
                value.SupplierId);

            return View(value);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Update(Product product)
        {
            _productRepository.Update(product);
            TempData["Success"] = "Ürün Başarıyla Güncellendi";
            return RedirectToAction("Index");
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            _productRepository.Delete(id);
            TempData["Success"] = "Ürün Başarıyla Silindi";
            return RedirectToAction("Index");
        }
       
    }
}
