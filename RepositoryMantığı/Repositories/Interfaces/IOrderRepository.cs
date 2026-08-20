using RepositoryMantığı.Models;



namespace RepositoryMantığı.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        List<Order> GetAll();
        Order GetById(int id);
        void Add(Order order);
        void Update(Order order);
        void Delete(int id);
        List<OrderDetail> GetOrderDetails(int orderId);
        List<Order> GetLastOrders();
        List<Customer> GetCustomers();
        List<Employee> GetEmployees();
        Customer GetCustomerById(string customerId);
        List<Order> Search(string text);
        List<Order> GetPaged(int page, int pageSize);
        int GetCount();

    }
}
