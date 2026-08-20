using Microsoft.AspNetCore.Mvc;
using RepositoryMantığı.Models;
using RepositoryMantığı.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace RepositoryMantığı.Controllers
{
    [Authorize]
    public class CategoryController : BaseController
    {
        private readonly ICategoryRepository _categoryRepository;
        public CategoryController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
            
        public IActionResult Index(string search)
        {
            var values = string.IsNullOrWhiteSpace(search)
                ? _categoryRepository.GetAll()
                : _categoryRepository.Search(search);

            return View(values);
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            var value = _categoryRepository.GetById(id);

            if (value == null)
                return NotFound();

            return View(value);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Category(Category category)
        {
            _categoryRepository.Add(category);
            TempData["Success"] = "Kategori Başarıyla Eklendi ";
            return RedirectToAction("Index");
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Update(int id)
        {
            var value = _categoryRepository.GetById(id);
            if (value == null)
                return NotFound();
            return View(value);
        }
        [Authorize(Roles="Admin")]
        [HttpPost]
        public IActionResult Update(Category category)
        {
            _categoryRepository.Update(category);
            TempData["Success"] = "Kategori Başarıyla Güncellendi";
            return RedirectToAction("Index");
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            _categoryRepository.Delete(id);
            TempData["Success"] = "Kategori Başarıyla Silindi";
            return RedirectToAction("Index");
        }
    }
}
