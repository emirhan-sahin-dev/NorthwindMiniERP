using Microsoft.AspNetCore.Mvc;
using RepositoryMantığı.Models;
using RepositoryMantığı.Repositories;
using RepositoryMantığı.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace RepositoryMantığı.Controllers
{
    [Authorize]
    public class SupplierController : BaseController
    {
        private readonly ISupplierRepository _supplierRepository;
        public SupplierController(ISupplierRepository supplierRepository)
        {
            _supplierRepository = supplierRepository;
        }

        public IActionResult Index(string search)
        {
            var values = string.IsNullOrWhiteSpace(search)
                ? _supplierRepository.GetAll()
                : _supplierRepository.Search(search);

            return View(values);
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            var value = _supplierRepository.GetById(id);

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
        public IActionResult Create(Supplier supplier)
        {
            _supplierRepository.Add(supplier);
            TempData["Success"] = "Tedarikçi Başarıyla eklendi";
            return RedirectToAction("Index");
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Update(int id)
        {
            var value = _supplierRepository.GetById(id);
            if (value == null)
                return NotFound();

            return View(value);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Update(Supplier suplier)
        {
            _supplierRepository.Update(suplier);
            TempData["Success"] = "Tedarikçi Başaryla Güncellendi";
            return RedirectToAction("Index");
        }

    }
}
