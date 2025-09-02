namespace Lab9EntityFrameworkCoreCustomer.App.Models
{
    public class Catagory
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<Product> Products { get; set; }
        public override string ToString()
        {
            return $"Id: {Id}\n Name: {Name}\n Description: {Description}\n";
        }
    }
}
