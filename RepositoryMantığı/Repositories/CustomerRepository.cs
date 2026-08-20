using RepositoryMantığı.Models;
using RepositoryMantığı.Repositories.Interfaces;






namespace RepositoryMantığı.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly NorthwindContext _context;

        public CustomerRepository(NorthwindContext context)
        {
            _context = context;
        }

        public List<Customer> GetAll()
        {
            return _context.Customers.ToList();
        }

        public Customer GetById(string id)
        {
            return _context.Customers.Find(id);
        }

        public void Add(Customer customer)
        {
            _context.Customers.Add(customer);
            _context.SaveChanges();

        }

        public void Update(Customer customer)
        {
            _context.Customers.Update(customer);
            _context.SaveChanges();
        }

        public void Delete(string id)
        {
            var customer = _context.Customers.Find(id);

            if(customer != null)
            {
                _context.Customers.Remove(customer);
                _context.SaveChanges();
            }

        }
        public List<Customer> Search(string text)
        {
            return _context.Customers
                .Where(x => x.CompanyName.Contains(text) ||
                            x.ContactName.Contains(text) ||
                            x.City.Contains(text) ||
                            x.Country.Contains(text))
                .ToList();
        }







    }
}
