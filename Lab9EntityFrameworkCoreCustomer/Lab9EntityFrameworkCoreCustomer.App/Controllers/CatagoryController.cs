using Lab9EntityFrameworkCoreCustomer.App.Models;
using Lab9EntityFrameworkCoreCustomer.App.Services;

namespace Lab9EntityFrameworkCoreCustomer.App.Controllers
{
    public class CatagoryController
    {
        private readonly CatagoryService _catagoryService;
        public CatagoryController()
        {
            _catagoryService = new CatagoryService();
        }

        public void GetAllCatagories()
        {
            var catagories = _catagoryService.GetAll();
            if (catagories.Count != 0)
                foreach (var catagory in catagories)
                {
                    Console.WriteLine(catagory);
                }
            else
            {
                Console.WriteLine("Data not found");
            }
        }
        public void CreateCatagory()
        {
            Console.WriteLine("Please add information for catagory:");
            Console.WriteLine("Enter Name:");
            string name = Console.ReadLine();
            Console.WriteLine("Enter Description:");
            string description = Console.ReadLine();

            var catagory = new Catagory
            {
                Name = name,
                Description = description
            };

            _catagoryService.Create(catagory);
            Console.WriteLine("Catagory created successfully.");
        }
        public void GetCatagoryById()
        {
            Console.WriteLine("Enter Id:");
            Id: string strId = Console.ReadLine();
            bool isCorrect = int.TryParse(strId, out int id);
            if (!isCorrect)
            {
                Console.WriteLine("Wrong format");
                goto Id;
            }
            var catagory = _catagoryService.GetById(id);
            Console.WriteLine(catagory);
        }
        public void UpdateCatagory()
        {
            Console.WriteLine("Enter Id:");
            Id: string strId = Console.ReadLine();
            bool isCorrect = int.TryParse(strId, out int id);
            if (!isCorrect)
            {
                Console.WriteLine("Wrong format");
                goto Id;
            }
            var exsistingCatagory = _catagoryService.GetById(id);
            Console.WriteLine("Please add information of Catagory:");
            Console.WriteLine("Enter Name:");
            string name = Console.ReadLine();
            Console.WriteLine("Enter Description:");
            string description = Console.ReadLine();

            if (exsistingCatagory != null)
            {
                exsistingCatagory.Name = name;
                exsistingCatagory.Description = description;
            }
            else
            {
                Console.WriteLine("Data not found");
                return;
            }
            _catagoryService.Update(exsistingCatagory);
            Console.WriteLine("Updated succesfully.");
        }
        public void DeleteCatagory()
        {
            Console.WriteLine("Enter Id:");
            Id: string strId = Console.ReadLine();
            bool isCorrect = int.TryParse(strId, out int id);
            if (!isCorrect)
            {
                Console.WriteLine("Wrong format");
                goto Id;
            }
            _catagoryService.Delete(id);
            Console.WriteLine("Deleted successfully.");
        }
    }
}
