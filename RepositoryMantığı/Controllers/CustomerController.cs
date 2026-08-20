using RepositoryMantığı.Models;
using Microsoft.AspNetCore.Mvc;
using RepositoryMantığı.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace RepositoryMantığı.Controllers
{
    [Authorize]
    public class CustomerController : BaseController
    {
        private readonly ICustomerRepository _customerRepository;
       
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
        public CustomerController(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public IActionResult Index(string search)
        {
            
            var values = string.IsNullOrWhiteSpace(search)
                ? _customerRepository.GetAll()
                : _customerRepository.Search(search);
            return View(values);
        }
        [HttpGet]
        public IActionResult Details(string id)
        {
            var value = _customerRepository.GetById(id);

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
        public IActionResult Create(Customer customer)
        {
           if(!ModelState.IsValid)
            {
                return View(customer);
            }
           
            _customerRepository.Add(customer);
            TempData["Success"] = "Müşteri başarıyla oluşturuldu.";
            return RedirectToAction("Index");

        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Update(string id)
        {
         
            var customer = _customerRepository.GetById(id);
            if(customer==null)
            {
                return NotFound();
            }
            return View(customer);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Update(Customer customer)
        {   
            _customerRepository.Update(customer);
            TempData["Success"] = "Müşteri Başarıyla Güncellendi.";
            return RedirectToAction("Index");

        }
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(string id)
        {
         
            _customerRepository.Delete(id);
            TempData["Success"] = "Müşteri Başarıyla Silindi";
            return RedirectToAction("Index");
        }
    }
}
