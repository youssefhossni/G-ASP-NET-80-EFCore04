using ConsoleApp29.Context;
using ConsoleApp29.Helpers;
using ConsoleApp29.Models;
using Microsoft.EntityFrameworkCore;

using var context = new BankDbContext();

bool running = true;
while (running)
{
    Console.Clear();
    Console.WriteLine("========================================");
    Console.WriteLine("    National Bank - Management");
    Console.WriteLine("========================================");
    Console.WriteLine("  1) Add a new Customer");
    Console.WriteLine("  2) Open a new Account for a Customer");
    Console.WriteLine("  3) Update Account Status (Active / Closed)");
    Console.WriteLine("  4) Remove an Account from a Customer");
    Console.WriteLine("  5) List all Customers (with accounts)");
    Console.WriteLine("  0) Exit");
    Console.WriteLine("----------------------------------------");
    Console.Write("  Enter choice: ");

    string? choice = Console.ReadLine()?.Trim();
    Console.Clear();

    try
    {
        switch (choice)
        {
            case "1": AddCustomer(context); break;
            case "2": OpenAccount(context); break;
            case "3": UpdateAccountStatus(context); break;
            case "4": RemoveAccount(context); break;
            case "5": ListCustomers(context); break;
            case "0": running = false; continue;
            default:
                ConsoleHelper.Error("Invalid choice. Please enter a number from the menu.");
                break;
        }
    }
    catch (Exception ex)
    {
        ConsoleHelper.Error($"Unexpected error: {ex.Message}");
    }

    ConsoleHelper.Pause();
}

Console.WriteLine("Goodbye!");

// =====================================================
// 1) Add Customer
// =====================================================
static void AddCustomer(BankDbContext context)
{
    Console.WriteLine("--- Add New Customer ---");

    string fullName = ConsoleHelper.ReadRequiredString("Full Name");

    string nationalId;
    while (true)
    {
        nationalId = ConsoleHelper.ReadRequiredString("National ID", 14);

        if (nationalId.Length != 14 || !nationalId.All(char.IsDigit))
        {
            ConsoleHelper.Error("National ID must be exactly 14 digits.");
            continue;
        }
        if (context.Customers.Any(c => c.NationalId == nationalId))
        {
            ConsoleHelper.Error("A customer with this National ID already exists.");
            continue;
        }
        break;
    }

    DateTime dob = ConsoleHelper.ReadDate("Date of Birth");

    string email;
    while (true)
    {
        email = ConsoleHelper.ReadRequiredString("Email");
        if (email.Contains('@') && email.Contains('.')) break;
        ConsoleHelper.Error("Please enter a valid email address.");
    }

    string phone;
    while (true)
    {
        phone = ConsoleHelper.ReadRequiredString("Phone", 20);
        if (phone.All(char.IsDigit)) break;
        ConsoleHelper.Error("Phone must contain digits only.");
    }

    string address = ConsoleHelper.ReadRequiredString("Address", 250);
    CustomerType type = ConsoleHelper.ReadEnum<CustomerType>("Customer Type");

    var customer = new Customer
    {
        FullName = fullName,
        NationalId = nationalId,
        DateOfBirth = dob,
        Email = email,
        PhoneNumber = phone,
        Address = address,
        CustomerType = type
    };

    context.Customers.Add(customer);
    context.SaveChanges();

    Console.WriteLine();
    ConsoleHelper.Success($"Customer created successfully. CustomerId = {customer.Id}");
}

// =====================================================
// 2) Open Account
// =====================================================
static void OpenAccount(BankDbContext context)
{
    Console.WriteLine("--- Open New Account ---");

    string accountNumber;
    while (true)
    {
        accountNumber = ConsoleHelper.ReadRequiredString("Account Number", 20);
        if (!context.Accounts.Any(a => a.AccountNumber == accountNumber)) break;
        ConsoleHelper.Error("An account with this number already exists.");
    }

    AccountType accountType = ConsoleHelper.ReadEnum<AccountType>("Account Type");
    string branchCode = ConsoleHelper.ReadRequiredString("Branch Code", 20).ToUpper();
    int customerId = ConsoleHelper.ReadInt("Customer Id");
    OwnershipType ownership = ConsoleHelper.ReadEnum<OwnershipType>("Ownership Role");

    ConsoleHelper.Info($"Validating branch '{branchCode}' and customer #{customerId}...");

    if (!context.Branches.Any(b => b.Code == branchCode))
    {
        ConsoleHelper.Error($"Branch '{branchCode}' does not exist.");
        return;
    }
    if (!context.Customers.Any(c => c.Id == customerId))
    {
        ConsoleHelper.Error($"Customer #{customerId} does not exist.");
        return;
    }

    var account = new Account
    {
        AccountNumber = accountNumber,
        AccountType = accountType,
        BranchCode = branchCode,
        CurrentBalance = 0,
        OpeningDate = DateTime.Now
    };

    var link = new CustomerAccount
    {
        CustomerId = customerId,
        Account = account,
        OwnershipType = ownership,
        OwnershipStartDate = DateTime.Now,
        AccountStatus = AccountStatus.Active
    };

    context.Accounts.Add(account);
    context.CustomerAccounts.Add(link);
    context.SaveChanges();

    ConsoleHelper.Success($"Account '{accountNumber}' created and linked to customer {customerId} as {ownership} owner.");
}

// =====================================================
// 3) Update Account Status
// =====================================================
static void UpdateAccountStatus(BankDbContext context)
{
    Console.WriteLine("--- Update Account Status ---");

    string accountNumber = ConsoleHelper.ReadRequiredString("Account Number", 20);
    int customerId = ConsoleHelper.ReadInt("Customer Id");

    var link = context.CustomerAccounts
        .FirstOrDefault(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId);

    if (link == null)
    {
        ConsoleHelper.Error("No link found between this account and customer.");
        return;
    }

    AccountStatus newStatus = ConsoleHelper.ReadEnum<AccountStatus>("New Status");
    link.AccountStatus = newStatus;
    context.SaveChanges();

    ConsoleHelper.Success($"Status updated to {newStatus}.");
}

// =====================================================
// 4) Remove Account from Customer
// =====================================================
static void RemoveAccount(BankDbContext context)
{
    Console.WriteLine("--- Remove Account From Customer ---");

    string accountNumber = ConsoleHelper.ReadRequiredString("Account Number", 20);
    int customerId = ConsoleHelper.ReadInt("Customer Id");

    var link = context.CustomerAccounts
        .FirstOrDefault(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId);

    if (link == null)
    {
        ConsoleHelper.Error("No link found between this account and customer.");
        return;
    }

    context.CustomerAccounts.Remove(link);
    context.SaveChanges();

    Console.WriteLine();
    ConsoleHelper.Success("Ownership link deleted.");

    // لو ده كان آخر مالك، نمسح الحساب كمان (لو مفيهوش معاملات)
    bool hasOtherOwners = context.CustomerAccounts.Any(ca => ca.AccountNumber == accountNumber);
    if (!hasOtherOwners)
    {
        var account = context.Accounts.Find(accountNumber);
        if (account != null)
        {
            bool hasTransactions = context.Transactions.Any(t => t.AccountNumber == accountNumber);
            if (hasTransactions)
            {
                ConsoleHelper.Info($"That was the last owner, but account '{accountNumber}' has transactions so it was kept.");
            }
            else
            {
                context.Accounts.Remove(account);
                context.SaveChanges();
                ConsoleHelper.Info($"That was the last owner - account '{accountNumber}' was also removed.");
            }
        }
    }
}

// =====================================================
// 5) List Customers (Eager Loading)
// =====================================================
static void ListCustomers(BankDbContext context)
{
    Console.WriteLine("--- All Customers ---");
    Console.WriteLine();

    var customers = context.Customers
        .Include(c => c.CustomerAccounts)
            .ThenInclude(ca => ca.Account)
                .ThenInclude(a => a.Branch)
        .OrderBy(c => c.Id)
        .ToList();

    if (customers.Count == 0)
    {
        ConsoleHelper.Info("No customers found.");
        return;
    }

    foreach (var c in customers)
    {
        Console.WriteLine($"  #{c.Id} {c.FullName} ({c.CustomerType})");

        if (c.CustomerAccounts.Count == 0)
        {
            Console.WriteLine("      (no accounts)");
            continue;
        }

        foreach (var ca in c.CustomerAccounts)
        {
            var a = ca.Account;
            Console.WriteLine(
                $"      {a.AccountNumber,-8} {a.AccountType,-9} Balance: {a.CurrentBalance,12:N2}   " +
                $"{ca.OwnershipType,-9} {ca.AccountStatus,-7} @ {a.Branch.Name}");
        }
    }
}