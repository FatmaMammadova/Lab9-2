namespace Lab9EntityFrameworkCoreCustomer.App.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int CatagoryId { get; set; }
       
        public Catagory Catagory { get; set; }

        public override string ToString()
        {
            return $"Id: {Id}\n" +
                   $" Name: {Name}\n " +
                   $"Description: {Description}\n " +
                   $"Price: {Price}\n " +
                   $"Stock: {Stock}\n " +
                   $"Catagory: {Catagory.Name}";
        }
    }
}
