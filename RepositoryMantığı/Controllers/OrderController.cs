using Microsoft.AspNetCore.Mvc;
using RepositoryMantığı.Models;
using RepositoryMantığı.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace RepositoryMantığı.Controllers
{
    [Authorize]
    public class OrderController : BaseController
    {
        private readonly IOrderRepository _orderRepository;
        public OrderController(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }
        public IActionResult Index(string search, int page = 1)
        {
            const int pageSize = 40;

            List<Order> values;

            if (string.IsNullOrWhiteSpace(search))
            {
                values = _orderRepository.GetPaged(page, pageSize);

                ViewBag.TotalPages =
                    (int)Math.Ceiling((double)_orderRepository.GetCount() / pageSize);
            }
            else
            {
                values = _orderRepository.Search(search);

                ViewBag.TotalPages = 1;
            }

            ViewBag.Page = page;
            ViewBag.Search = search;

            return View(values);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Customers = new SelectList(
                _orderRepository.GetCustomers(),
                "CustomerId",
                "CompanyName");
            ViewBag.Employees = new SelectList(
                _orderRepository.GetEmployees()
                .Select(x => new
                {
                    x.EmployeeId,
                    FullName = x.FirstName + " " + x.LastName
                }),
                "EmployeeId",
                "FullName");

            ViewBag.Freights = new SelectList(new List<SelectListItem>
            {
                new SelectListItem { Text= "Standart (50₺)", Value="50" },
                new SelectListItem { Text="Hızlı(100₺)", Value="100" },
                new SelectListItem { Text="Ekspres(200₺)",Value="200" }

            }, "Value", "Text");

            var order = new Order
            {
                OrderDate = DateTime.Today
            };
            return View(order);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Create(Order order)
        {
            _orderRepository.Add(order);
            TempData["Success"] = "Sipariş Başarıyla Eklendi ";
            return RedirectToAction("Index");
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Update(int id)
        {
            var value = _orderRepository.GetById(id);
            if (value == null)
                return NotFound();
            return View(value);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Update(Order order)
        {
            _orderRepository.Update(order);
            TempData["Success"] = "Sipraiş Başarıyla Güncellendi";
            return RedirectToAction("Index");
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            _orderRepository.Delete(id);
            TempData["Success"] = "Sipraiş Başarıyla Silindi";
            return RedirectToAction("Index");
        }
        public IActionResult Details(int id)
        {
            var values = _orderRepository.GetOrderDetails(id);
            return View(values);
        }
        [HttpGet]
        public JsonResult GetCustomerInfo(string id)
        {
            var customer = _orderRepository.GetCustomerById(id);

            if (customer == null)
                return Json(null);

            return Json(new
            {
                shipName = customer.CompanyName,
                shipCity = customer.City,
                shipCountry = customer.Country
            });
        }

    }
}
