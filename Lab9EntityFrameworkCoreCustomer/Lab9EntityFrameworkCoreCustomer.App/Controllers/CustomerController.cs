using Lab9EntityFrameworkCoreCustomer.App.Models;
using Lab9EntityFrameworkCoreCustomer.App.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Update.Internal;

namespace Lab9EntityFrameworkCoreCustomer.App.Controllers
{
    internal class CustomerController
    {
        private readonly CustomerService _customerService;
        public CustomerController()
        {
            _customerService = new CustomerService();
        }

        public void GetAllCustomers()
        {
            var customers = _customerService.GetAll();
            if (customers.Count != 0)
                foreach (var customer in customers)
                {
                    Console.WriteLine(customer);
                }
            else
            {
                Console.WriteLine("Data not found");
            }
        }
        public void CreateCustomer()
        {
            Console.WriteLine("Please add information of customer:");
            Console.WriteLine("Enter Name:");
            string fullName = Console.ReadLine();
            Console.WriteLine("Enter Age:");
            Age: string strAge = Console.ReadLine();
            bool isCorrect = int.TryParse(strAge, out int age);
            if (!isCorrect)
            {
                Console.WriteLine("Wrong format");
                goto Age;
            }
            Console.WriteLine("Enter Email:");
            string email = Console.ReadLine();
            Console.WriteLine("Enter Address:");
            string address = Console.ReadLine();

            var customer = new Customer
            {
                FullName = fullName,
                Age = age,
                Email = email,
                Address = address
            };

            _customerService.Create(customer);
            Console.WriteLine("Customer created successfully.");
        }
        public void GetCustomerById()
        {
            Console.WriteLine("Enter Id:");
            Id: string strId = Console.ReadLine();
            bool isCorrect = int.TryParse(strId, out int id);
            if (!isCorrect)
            {
                Console.WriteLine("Wrong format");
                goto Id;
            }
            var customer = _customerService.GetById(id);
            Console.WriteLine(customer);
        }
        public void UpdateCustomer()
        {
            Console.WriteLine("Enter Id:");
            Id: string strId = Console.ReadLine();
            bool isCorrect = int.TryParse(strId, out int id);
            if (!isCorrect)
            {
                Console.WriteLine("Wrong format");
                goto Id;
            }
            var exsistingCustomer = _customerService.GetById(id);
            Console.WriteLine("Please add information of customer:");
            Console.WriteLine("Enter Name:");
            string fullName = Console.ReadLine();
            Console.WriteLine("Enter Age:");
            Age: string strAge = Console.ReadLine();
            bool isCorrect1 = int.TryParse(strAge, out int age);
            if (!isCorrect1)
            {
                Console.WriteLine("Wrong format");
                goto Age;
            }
            Console.WriteLine("Enter Email:");
            string email = Console.ReadLine();
            Console.WriteLine("Enter Address:");
            string address = Console.ReadLine();

            if (exsistingCustomer != null)
            {
                exsistingCustomer.FullName = fullName;
                exsistingCustomer.Age = age;
                exsistingCustomer.Email = email;
                exsistingCustomer.Address = address;
            }
            else
            {
                Console.WriteLine("Data not found");
                return;
            }
            _customerService.Update(exsistingCustomer);
            Console.WriteLine("Updated succesfully.");
        }
        public void DeleteCustomer()
        {
            Console.WriteLine("Enter Id:");
            Id: string strId = Console.ReadLine();
            bool isCorrect = int.TryParse(strId, out int id);
            if (!isCorrect)
            {
                Console.WriteLine("Wrong format");
                goto Id;
            }
            _customerService.Delete(id);
            Console.WriteLine("Deleted successfully.");
        }
        public void GetCustomersByAge()
        {
            Console.WriteLine("Enter the age you want:");
            MinAge: string strMinAge = Console.ReadLine();
            bool isCorrect = int.TryParse(strMinAge, out int minAge);
            if (!isCorrect)
            {
                Console.WriteLine("Wrong format");
                goto MinAge;
            }
            var customers = _customerService.GetByAge(minAge);
            foreach( var customer in customers )
            {
                Console.WriteLine(customer);
            }
        }
    }
}
