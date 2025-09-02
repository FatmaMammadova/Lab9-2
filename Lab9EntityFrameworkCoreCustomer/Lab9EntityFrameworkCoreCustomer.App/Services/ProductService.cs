using Lab9EntityFrameworkCoreCustomer.App.Data;

namespace Lab9EntityFrameworkCoreCustomer.App.Services
{
    public class ProductService
    {
        private readonly AppDbContext _context;
        public ProductService()
        {
            _context = new AppDbContext();
        }

        
    }
}
