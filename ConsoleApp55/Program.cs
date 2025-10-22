using System;

class Program
{
    static void Main()
    {
        var service = new CustomerService("Customers.csv");
        int choice;

        do
        {
            Console.WriteLine("\n CUSTOMER MANAGEMENT SYSTEM");
            Console.WriteLine("1. qvela momxmareblis naxva");
            Console.WriteLine("2. momxmareblis mozebna ID-it");
            Console.WriteLine("3. axali momxmareblis damateba");
            Console.WriteLine("4. momxmareblis redaqtireba");
            Console.WriteLine("5. momxmareblis washla");
            Console.WriteLine("6. gamosvla");
            Console.Write("airchieT moqmedeba: ");

            choice = int.Parse(Console.ReadLine());
            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    var customers = service.GetAllCustomers();
                    if (customers.Count == 0)
                        Console.WriteLine("❗ faili carielia an ar moidzebna.");
                    else
                        foreach (var c in customers) Console.WriteLine(c);
                    break;

                case 2:
                    Console.Write("sheiyvanet momxmareblis ID: ");
                    int id = int.Parse(Console.ReadLine());
                    var single = service.GetSingleCustomer(id);
                    Console.WriteLine(single != null ? single.ToString() : "❌ ver moidzebna!");
                    break;

                case 3:
                    var newCustomer = new Customer();
                    Console.Write("Customer ID: ");
                    newCustomer.CustomerId = int.Parse(Console.ReadLine());
                    Console.Write("saxeli: ");
                    newCustomer.FirstName = Console.ReadLine();
                    Console.Write("gvari: ");
                    newCustomer.LastName = Console.ReadLine();
                    Console.Write("el-fosta: ");
                    newCustomer.Email = Console.ReadLine();
                    Console.Write("telefoni: ");
                    newCustomer.Phone = Console.ReadLine();
                    service.AddCustomer(newCustomer);
                    break;

                case 4:
                    Console.Write("sheiyvanet momxmareblis ID redaqtirebisTvis: ");
                    int updateId = int.Parse(Console.ReadLine());
                    var existing = service.GetSingleCustomer(updateId);
                    if (existing == null)
                    {
                        Console.WriteLine("❌ ver moidzebna!");
                        break;
                    }
                    Console.Write("axali saxeli: ");
                    existing.FirstName = Console.ReadLine();
                    Console.Write("axali gvari: ");
                    existing.LastName = Console.ReadLine();
                    Console.Write("axali el-fosta: ");
                    existing.Email = Console.ReadLine();
                    Console.Write("axali telefoni: ");
                    existing.Phone = Console.ReadLine();
                    service.UpdateCustomer(existing);
                    break;

                case 5:
                    Console.Write("sheiyvanet momxmareblis ID washlisTvis: ");
                    int deleteId = int.Parse(Console.ReadLine());
                    service.DeleteCustomer(deleteId);
                    break;

                case 6:
                    Console.WriteLine("programidan gasvla.");
                    break;

                default:
                    Console.WriteLine("araswori archevani! gTxiT scadet Tavidan.");
                    break;
            }

        } while (choice != 6);
    }
}