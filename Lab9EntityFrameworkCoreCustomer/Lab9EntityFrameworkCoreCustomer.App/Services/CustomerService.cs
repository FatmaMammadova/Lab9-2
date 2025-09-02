using Lab9EntityFrameworkCoreCustomer.App.Data;
using Lab9EntityFrameworkCoreCustomer.App.Models;

namespace Lab9EntityFrameworkCoreCustomer.App.Services
{
    public class CustomerService
    {
        private readonly AppDbContext _context;
        public CustomerService()
        {
            _context = new AppDbContext();
        }
        public List<Customer> GetAll()
        {
            return _context.Customers.ToList();
        }
        public void Create(Customer customer)
        {
            _context.Customers.Add(customer);
            _context.SaveChanges();
        }
        public Customer GetById(int id)
        {
            var customer = _context.Customers.SingleOrDefault(x => x.Id == id);
            if (customer == null)
            {
                Console.WriteLine("Data not found.");
                return null;
            }
            return customer;
        }
        public void Update(Customer customer)
        {
            _context.Customers.Update(customer);
            _context.SaveChanges ();
        }
        public void Delete(int id)
        {
            var customer = GetById(id);
            _context.Customers.Remove(customer);
            _context.SaveChanges();
        }
        public List<Customer> GetByAge(int minAge)
        {
            return _context.Customers.Where(s => s.Age > minAge).ToList();
        }
    }
}
