using RepositoryMantığı.Models;
using RepositoryMantığı.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace RepositoryMantığı.Repositories
{
    public class OrderRepository:IOrderRepository
    {
        private readonly NorthwindContext _context;
        public OrderRepository(NorthwindContext context)
        {
            _context = context; 
        }
        public List<Order> GetAll()
        {
            return _context.Orders
                .Include(x => x.Customer)
                .Include(x => x.Employee)
                .ToList();
        }
        public Order GetById(int id )
        {
            return _context.Orders.Find(id);
        }
        public void Add(Order order)
        {
            _context.Orders.Add(order);
            _context.SaveChanges();


        }
        public void Update(Order order)
        {
            _context.Orders.Update(order);
            _context.SaveChanges();
        }
        public void Delete(int id)
        {
            var order = _context.Orders.Find(id);

            if (order!=null)
            {
                _context.Orders.Remove(order);
                _context.SaveChanges();
            }
                     
        }
        public List<OrderDetail> GetOrderDetails(int OrderId)
        {
            return _context.OrderDetails
                .Include(x =>x.Product)
                .Where(x => x.OrderId == OrderId)
                .ToList();
        }
        public List<Order> GetLastOrders()
        {
            return _context.Orders
                .OrderByDescending(x => x.OrderId)
                .Take(5)
                .ToList();
        }
        public List<Customer> GetCustomers()
        {
            return _context.Customers
                .OrderBy(x => x.CompanyName)
                .ToList();
        }

        public List<Employee> GetEmployees()
        {
            return _context.Employees
                .OrderBy(x => x.FirstName)
                .ThenBy(x => x.LastName)
                .ToList();
        }
        public Customer GetCustomerById(string customerId)
        {
            return _context.Customers.FirstOrDefault(x => x.CustomerId == customerId);
        }
        public List<Order> Search(string text)
        {
            return _context.Orders
                .Include(x => x.Customer)
                .Include(x => x.Employee)
                .Where(x =>
                    x.Customer.CompanyName.Contains(text) ||
                    (x.Employee.FirstName + " " + x.Employee.LastName).Contains(text))
                .ToList();
        }
        public List<Order> GetPaged(int page, int pageSize)
        {
            return _context.Orders
                .Include(x => x.Customer)
                .Include(x => x.Employee)
                .OrderByDescending(x => x.OrderId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }
        public int GetCount()
        {
            return _context.Orders.Count();
        }
    }
}
