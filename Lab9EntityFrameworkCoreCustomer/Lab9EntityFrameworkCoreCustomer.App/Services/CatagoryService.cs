using Lab9EntityFrameworkCoreCustomer.App.Data;
using Lab9EntityFrameworkCoreCustomer.App.Models;

namespace Lab9EntityFrameworkCoreCustomer.App.Services
{
    public class CatagoryService
    {
        private readonly AppDbContext _context;
        public CatagoryService()
        {
            _context = new AppDbContext();
        }
        public List<Catagory> GetAll()
        {
            return _context.Catagory.ToList();
        }
        public void Create(Catagory catagory)
        {
            _context.Catagory.Add(catagory);
            _context.SaveChanges();
        }
        public Catagory GetById(int id)
        {
            var catagory = _context.Catagory.SingleOrDefault(x => x.Id == id);
            if (catagory == null)
            {
                Console.WriteLine("Data not found.");
                return null;
            }
            return catagory;
        }
        public void Update(Catagory catagory)
        {
            _context.Catagory.Update(catagory);
            _context.SaveChanges();
        }
        public void Delete(int id)
        {
            var catagory = GetById(id);
            _context.Catagory.Remove(catagory);
            _context.SaveChanges();
        }

    }
}
