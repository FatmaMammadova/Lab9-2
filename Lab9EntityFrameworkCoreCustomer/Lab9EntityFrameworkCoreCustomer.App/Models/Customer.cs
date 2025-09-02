namespace Lab9EntityFrameworkCoreCustomer.App.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public override string ToString()
        {
            return $"Id: {Id}\n" +
                 $" FullName: {FullName}\n " +
                 $"Age: {Age}\n " +
                 $"Email: {Email}\n " +
                 $"Address: {Address}\n" +
                 $"------------------------";
        }
    }
}
