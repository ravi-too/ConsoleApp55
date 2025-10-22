using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class CustomerService
{
    private readonly string _filePath;

    public CustomerService(string filePath)
    {
        _filePath = filePath;
    }

   
    public List<Customer> GetAllCustomers()
    {
        var customers = new List<Customer>();

        if (!File.Exists(_filePath))
            return customers;

        var lines = File.ReadAllLines(_filePath);
        foreach (var line in lines.Skip(1))  
        {
            var values = line.Split(',');
            if (values.Length < 5) continue;

            customers.Add(new Customer
            {
                CustomerId = int.Parse(values[0]),
                FirstName = values[1],
                LastName = values[2],
                Email = values[3],
                Phone = values[4]
            });
        }
        return customers;
    }

 
    public Customer GetSingleCustomer(int customerId)
    {
        return GetAllCustomers().FirstOrDefault(c => c.CustomerId == customerId);
    }

   
    public int AddCustomer(Customer model)
    {
        var customers = GetAllCustomers();

        if (customers.Any(c => c.CustomerId == model.CustomerId))
        {
            Console.WriteLine("useris id ukve arsebos!");
            return 0;
        }

        using (var writer = File.AppendText(_filePath))
        {
            writer.WriteLine($"{model.CustomerId},{model.FirstName},{model.LastName},{model.Email},{model.Phone}");
        }

        Console.WriteLine("user warmatebit daemata!");
        return 1;
    }

    
    public int UpdateCustomer(Customer model)
    {
        var customers = GetAllCustomers();
        var existing = customers.FirstOrDefault(c => c.CustomerId == model.CustomerId);
        if (existing == null)
        {
            Console.WriteLine(" user ver moidzebna!");
            return 0;
        }

        existing.FirstName = model.FirstName;
        existing.LastName = model.LastName;
        existing.Email = model.Email;
        existing.Phone = model.Phone;


        var lines = new List<string> { "CustomerId,FirstName,LastName,Email,Phone" };
        lines.AddRange(customers.Select(c => $"{c.CustomerId},{c.FirstName},{c.LastName},{c.Email},{c.Phone}"));
        File.WriteAllLines(_filePath, lines);

        Console.WriteLine("user ganaxlda warmabtebiT!");
        return 1;
    }

   
    public int DeleteCustomer(int customerId)
    {
        var customers = GetAllCustomers();
        var target = customers.FirstOrDefault(c => c.CustomerId == customerId);
        if (target == null)
        {
            Console.WriteLine("user ver moidzebna!");
            return 0;
        }

        customers.Remove(target);

       
        var lines = new List<string> { "CustomerId,FirstName,LastName,Email,Phone" };
        lines.AddRange(customers.Select(c => $"{c.CustomerId},{c.FirstName},{c.LastName},{c.Email},{c.Phone}"));
        File.WriteAllLines(_filePath, lines);

        Console.WriteLine("user warmatebit waishala!");
        return 1;
    }
}
