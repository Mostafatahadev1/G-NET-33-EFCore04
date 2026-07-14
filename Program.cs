using G_NET_33_EFCore04.Data;
using G_NET_33_EFCore04.Entities;
using G_NET_33_EFCore04.Enums;
using Microsoft.EntityFrameworkCore;

internal class Program
{
    private static void Main(string[] args)
    {
        using BankDbContext context = new BankDbContext();

        bool exit = false;

        while (!exit)
        {
            Console.Clear();

            Console.WriteLine("====================================");
            Console.WriteLine("      National Bank - Management");
            Console.WriteLine("====================================");
            Console.WriteLine("1) Add a new Customer");
            Console.WriteLine("2) Open a new Account for a Customer");
            Console.WriteLine("3) Update Account Status");
            Console.WriteLine("4) Remove an Account from a Customer");
            Console.WriteLine("5) List all Customers (with accounts)");
            Console.WriteLine("0) Exit");
            Console.WriteLine("------------------------------------");

            Console.Write("Enter Choice : ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddCustomer(context);
                    break;

                case "2":
                    OpenAccount(context);
                    break;

                case "3":
                    UpdateAccountType(context);
                    break;

                case "4":
                    RemoveAccount(context);
                    break;

                case "5":
                    ListCustomers(context);
                    break;

                case "0":
                    exit = true;
                    break;

                default:
                    Console.WriteLine("Invalid Choice");
                    Pause();
                    break;
            }
        }
    }
    #region Add Customer 

    static void AddCustomer(BankDbContext context)
    {
        Console.Clear();
        Console.WriteLine("---- Add New Customer ----");

        Console.Write("Full Name : ");
        string fullName = Console.ReadLine();

        Console.Write("National Id : ");
        string nationalId = Console.ReadLine();

        Console.Write("Date Of Birth : ");
        DateTime dob = DateTime.Parse(Console.ReadLine());

        Console.Write("Email : ");
        string email = Console.ReadLine();

        Console.Write("Phone : ");
        string phone = Console.ReadLine();

        Console.Write("Address : ");
        string address = Console.ReadLine();

        Console.WriteLine("Customer Type");
        Console.WriteLine("1) Individual");
        Console.WriteLine("2) Business");

        int typeChoice = int.Parse(Console.ReadLine());

        CustomerType customerType =
            typeChoice == 1 ? CustomerType.Individual : CustomerType.Business;

        Customer customer = new Customer()
        {
            FullName = fullName,
            NationalId = nationalId,
            DateOfBirth = dob,
            Email = email,
            PhoneNumber = phone,
            Address = address,
            CustomerType = customerType
        };

        context.Customers.Add(customer);
        context.SaveChanges();

        Console.WriteLine($"Customer Created Successfully. CustomerId = {customer.Id}");

        Pause();
    }
    #endregion

    #region Open Account (Stub)
    static void OpenAccount(BankDbContext context)
    {
        Console.Clear();
        Console.WriteLine("---- Open Account ----");

        Console.Write("Enter Account Number: ");
        string accNumber = Console.ReadLine();

        Console.WriteLine("Account Type:");
        Console.WriteLine("1) Saving");
        Console.WriteLine("2) Current");

        int type = int.Parse(Console.ReadLine());

        Console.Write("Branch Code: ");
        string branchCode = Console.ReadLine();

        var account = new Account
        {
            AccountNumber = accNumber,
            AccountType = type == 1 ? AccountType.Savings: AccountType.Current,
            OpeningDate = DateTime.Now,
            Balance = 0,
            BranchCode = branchCode
        };

        context.Accounts.Add(account);
        context.SaveChanges();

        Console.WriteLine("Account created successfully!");

        Pause();
    }

    #endregion

    #region Update Account Status (Stub)
    static void UpdateAccountType(BankDbContext context)
    {
        Console.Clear();
        Console.WriteLine("---- Update Account Type ----");

        Console.Write("Enter Account Number: ");
        string accNumber = Console.ReadLine();

        var account = context.Accounts
            .FirstOrDefault(a => a.AccountNumber == accNumber);

        if (account == null)
        {
            Console.WriteLine("Account not found!");
            Pause();
            return;
        }

        Console.WriteLine("New Type:");
        Console.WriteLine("1) Saving");
        Console.WriteLine("2) Current");

        int type = int.Parse(Console.ReadLine());

        account.AccountType = type == 1 ? AccountType.Savings : AccountType.Current;

        context.SaveChanges();

        Console.WriteLine("Account updated successfully!");

        Pause();
    }
    #endregion

    #region Remove Account (Stub)
    static void RemoveAccount(BankDbContext context)
    {
        Console.Clear();
        Console.WriteLine("---- Remove Account ----");

        Console.Write("Enter Account Number: ");
        string accNumber = Console.ReadLine();

        var account = context.Accounts
            .FirstOrDefault(a => a.AccountNumber == accNumber);

        if (account == null)
        {
            Console.WriteLine("Account not found!");
            Pause();
            return;
        }

        context.Accounts.Remove(account);
        context.SaveChanges();

        Console.WriteLine("Account removed successfully!");

        Pause();
    }

    #endregion

    #region List Customers (Stub)
    static void ListCustomers(BankDbContext context)
    {
        Console.Clear();
        Console.WriteLine("---- Customers with Accounts ----");

        var customers = context.Customers
            .Include(c => c.CustomerAccounts)
                .ThenInclude(ca => ca.Account)
            .ToList();

        foreach (var customer in customers)
        {
            Console.WriteLine($"Customer: {customer.FullName}");

            foreach (var ca in customer.CustomerAccounts)
            {
                var acc = ca.Account;

                Console.WriteLine(
                    $"  -> Account: {acc.AccountNumber} | Type: {acc.AccountType} | Balance: {acc.Balance}");
            }

            Console.WriteLine("--------------------------------");
        }

        Pause();
    }
    #endregion


    static void Pause()
    {
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }
}