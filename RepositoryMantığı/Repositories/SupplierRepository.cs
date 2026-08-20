using RepositoryMantığı.Models;
using RepositoryMantığı.Repositories.Interfaces;

namespace RepositoryMantığı.Repositories
{
    public class SupplierRepository:ISupplierRepository
    {
        private readonly NorthwindContext _context;
        public SupplierRepository(NorthwindContext context)
        {
            _context = context;
        }

        public List<Supplier>GetAll()
        {
            return _context.Suppliers.ToList();
        }
        public Supplier GetById(int id)
        {
            return _context.Suppliers.Find(id);
                
        }
        public void Add(Supplier supplier)
        {
            _context.Suppliers.Add(supplier);
            _context.SaveChanges();
        }
        public void Update(Supplier supplier)
        {
            _context.Suppliers.Update(supplier);
            _context.SaveChanges();
        }
        public void Delete(int id)
        {
            var supplier = _context.Suppliers.Find(id);
            if(supplier!=null)
            {
                _context.Suppliers.Remove(supplier);
                _context.SaveChanges();
            }
        }
        public List<Supplier> Search(string search)
        {
            return _context.Suppliers
                .Where(x => x.CompanyName.Contains(search))
                .ToList();
        }
       
    }
}
