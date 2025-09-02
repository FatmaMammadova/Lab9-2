using Lab9EntityFrameworkCoreCustomer.App.Controllers;

CustomerController customerController = new CustomerController();
CatagoryController catagoryController = new CatagoryController();

void Menu()
{
    Console.WriteLine("Choose the option you want to do:");
    Console.WriteLine("1. GetAllCustomers");
    Console.WriteLine("2. GetCustomersById");
    Console.WriteLine("3. CreateCustomers");
    Console.WriteLine("4. UpdateCustomers");
    Console.WriteLine("5. DeleteCustomers");
    Console.WriteLine("6. GetCustomersByAge");
    Console.WriteLine("7. GetAllCatagories");
    Console.WriteLine("8. GetCatagoryById");
    Console.WriteLine("9. CreateCatagory");
    Console.WriteLine("10. UpdateCatagory");
    Console.WriteLine("11. DeleteCatagory");

}

while (true)
{

    Menu();
    Console.WriteLine("Enter the number of the operation you want to make:");
    Value: string strValue = Console.ReadLine();
    bool isCorrect = int.TryParse(strValue, out int value);
    if (!isCorrect)
    {
        Console.WriteLine("Wrong format");
        goto Value;
    }

    switch (value)
    {
        case 1:
            customerController.GetAllCustomers();
            break;
        case 2:
            customerController.GetCustomerById();
            break;
        case 3:
            customerController.CreateCustomer();
            break;
        case 4:
            customerController.UpdateCustomer();
            break;
        case 5:
            customerController.DeleteCustomer();
            break;
        case 6:
            customerController.GetCustomersByAge();
            break;
        case 7:
            catagoryController.GetAllCatagories();
            break;
        case 8:
            catagoryController.GetCatagoryById();
            break;
        case 9:
            catagoryController.CreateCatagory();
            break;
        case 10:
            catagoryController.UpdateCatagory();
            break;
        case 11:
            catagoryController.DeleteCatagory();
            break;
    }
    
}