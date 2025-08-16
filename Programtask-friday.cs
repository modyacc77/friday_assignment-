using System;
using System.Collections.Generic;
using System.Linq;

namespace session_fri_task
{
    abstract class Account
    {
        public int AccountNumber { get; set; }
        public double Balance { get; set; }
        public DateTime DateOpened { get; set; }
        public List<string> TransactionHistory { get; set; }
        public Account(int number, double balance)
        {
            AccountNumber = number;
            Balance = balance;
            DateOpened = DateTime.Now;
            TransactionHistory = new List<string>();
        }
        public abstract void Deposit(double amount);
        public abstract bool Withdraw(double amount);
    }

    class SavingsAccount : Account
    {
        public double InterestRate { get; set; }
        public SavingsAccount(int number, double balance, double rate) : base(number, balance)
        {
            InterestRate = rate;
        }
        public override void Deposit(double amount)
        {
            Balance += amount;
            TransactionHistory.Add($"Deposit: {amount}");
        }
        public override bool Withdraw(double amount)
        {
            if (Balance >= amount)
            {
                Balance -= amount;
                TransactionHistory.Add($"Withdraw: {amount}");
                return true;
            }
            TransactionHistory.Add($"Failed Withdraw: {amount}");
            return false;
        }
        public double CalculateMonthlyInterest()
        {
            return Balance * (InterestRate / 100 / 12);
        }
    }

    class CurrentAccount : Account
    {
        public double OverdraftLimit { get; set; }
        public CurrentAccount(int number, double balance, double overdraft) : base(number, balance)
        {
            OverdraftLimit = overdraft;
        }
        public override void Deposit(double amount)
        {
            Balance += amount;
            TransactionHistory.Add($"Deposit: {amount}");
        }
        public override bool Withdraw(double amount)
        {
            if (Balance + OverdraftLimit >= amount)
            {
                Balance -= amount;
                TransactionHistory.Add($"Withdraw: {amount}");
                return true;
            }
            TransactionHistory.Add($"Failed Withdraw: {amount}");
            return false;
        }
    }

    class Customer
    {
        public int CustomerID { get; set; }
        public string FullName { get; set; }
        public string NationalID { get; set; }
        public DateTime DateOfBirth { get; set; }
        public List<Account> Accounts { get; set; }
        public Customer(int id, string fullName, string nationalID, DateTime dob)
        {
            CustomerID = id;
            FullName = fullName;
            NationalID = nationalID;
            DateOfBirth = dob;
            Accounts = new List<Account>();
        }
    }

    class Bank
    {
        public string Name { get; set; }
        public string BranchCode { get; set; }
        public List<Customer> Customers { get; set; }
        private int nextCustomerID = 1;
        private int nextAccountNumber = 1001;
        public Bank(string name, string code)
        {
            Name = name;
            BranchCode = code;
            Customers = new List<Customer>();
        }
        public Customer AddCustomer(string fullName, string nationalID, DateTime dob)
        {
            var c = new Customer(nextCustomerID++, fullName, nationalID, dob);
            Customers.Add(c);
            return c;
        }
        public bool UpdateCustomer(int id, string newName, DateTime newDOB)
        {
            var c = Customers.FirstOrDefault(x => x.CustomerID == id);
            if (c != null)
            {
                c.FullName = newName;
                c.DateOfBirth = newDOB;
                return true;
            }
            return false;
        }
        public bool RemoveCustomer(int id)
        {
            var c = Customers.FirstOrDefault(x => x.CustomerID == id);
            if (c != null && c.Accounts.All(a => a.Balance == 0))
            {
                Customers.Remove(c);
                return true;
            }
            return false;
        }
        public List<Customer> SearchCustomer(string keyword)
        {
            return Customers.Where(c => c.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase) || c.NationalID.Contains(keyword)).ToList();
        }
        public Account CreateSavingsAccount(Customer c, double bal, double rate)
        {
            var acc = new SavingsAccount(nextAccountNumber++, bal, rate);
            c.Accounts.Add(acc);
            return acc;
        }
        public Account CreateCurrentAccount(Customer c, double bal, double overdraft)
        {
            var acc = new CurrentAccount(nextAccountNumber++, bal, overdraft);
            c.Accounts.Add(acc);
            return acc;
        }
        public static bool Transfer(Account from, Account to, double amount)
        {
            if (from == null || to == null)
            {
                Console.WriteLine("❌ Error: One of the accounts does not exist.");
                return false;
            }
            if (amount <= 0)
            {
                Console.WriteLine("❌ Error: Amount must be greater than zero.");
                return false;
            }
            if (from.Withdraw(amount))
            {
                to.Deposit(amount);
                from.TransactionHistory.Add($"- {amount} transferred to Account {to.AccountNumber}");
                to.TransactionHistory.Add($"+ {amount} received from Account {from.AccountNumber}");
                Console.WriteLine($"✅ Transfer successful: {amount} from Account {from.AccountNumber} to Account {to.AccountNumber}");
                return true;
            }
            else
            {
                Console.WriteLine("❌ Transfer failed: Insufficient balance.");
                return false;
            }
        }
        public double GetTotalBalance(Customer c) => c.Accounts.Sum(a => a.Balance);
        public void BankReport()
        {
            Console.WriteLine($"\n--- Bank Report: {Name} ---");
            foreach (var c in Customers)
            {
                Console.WriteLine($"Customer: {c.FullName} (ID: {c.CustomerID})");
                foreach (var a in c.Accounts)
                    Console.WriteLine($"   Account {a.AccountNumber}, Balance: {a.Balance}");
                Console.WriteLine($"   Total Balance: {GetTotalBalance(c)}");
            }
            Console.WriteLine("✅ Bank report generated successfully");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.Write("Enter Bank Name: ");
            string bankName = Console.ReadLine();
            Console.Write("Enter Branch Code: ");
            string code = Console.ReadLine();
            Bank bank = new Bank(bankName, code);
            while (true)
            {
                Console.WriteLine("\n--- Menu ---");
                Console.WriteLine("1. Add Customer");
                Console.WriteLine("2. Update Customer");
                Console.WriteLine("3. Remove Customer");
                Console.WriteLine("4. Search Customer");
                Console.WriteLine("5. Create Savings Account");
                Console.WriteLine("6. Create Current Account");
                Console.WriteLine("7. Deposit");
                Console.WriteLine("8. Withdraw");
                Console.WriteLine("9. Transfer");
                Console.WriteLine("10. Show Bank Report");
                Console.WriteLine("11. Show Transaction History");
                Console.WriteLine("0. Exit");
                Console.Write("Choice: ");
                string choice = Console.ReadLine();
                if (choice == "0") break;
                switch (choice)
                {
                    case "1":
                        Console.Write("Full Name: ");
                        string name = Console.ReadLine();
                        Console.Write("National ID: ");
                        string nid = Console.ReadLine();
                        Console.Write("Date of Birth (yyyy-mm-dd): ");
                        DateTime dob = DateTime.Parse(Console.ReadLine());
                        var c = bank.AddCustomer(name, nid, dob);
                        Console.WriteLine($"✅ Customer added successfully with ID {c.CustomerID}");
                        break;
                    case "2":
                        Console.Write("Customer ID: ");
                        int upId = int.Parse(Console.ReadLine());
                        Console.Write("New Name: ");
                        string newName = Console.ReadLine();
                        Console.Write("New Date of Birth: ");
                        DateTime newDob = DateTime.Parse(Console.ReadLine());
                        if (bank.UpdateCustomer(upId, newName, newDob))
                            Console.WriteLine("✅ Customer updated successfully");
                        else Console.WriteLine("❌ Customer not found");
                        break;
                    case "3":
                        Console.Write("Customer ID: ");
                        int delId = int.Parse(Console.ReadLine());
                        if (bank.RemoveCustomer(delId))
                            Console.WriteLine("✅ Customer removed successfully");
                        else Console.WriteLine("❌ Cannot remove (check balances)");
                        break;
                    case "4":
                        Console.Write("Search keyword: ");
                        string key = Console.ReadLine();
                        var res = bank.SearchCustomer(key);
                        foreach (var r in res)
                            Console.WriteLine($"ID: {r.CustomerID}, Name: {r.FullName}");
                        Console.WriteLine("✅ Search completed successfully");
                        break;
                    case "5":
                        Console.Write("Customer ID: ");
                        int sid = int.Parse(Console.ReadLine());
                        var sc = bank.Customers.FirstOrDefault(x => x.CustomerID == sid);
                        if (sc != null)
                        {
                            Console.Write("Balance: ");
                            double sbal = double.Parse(Console.ReadLine());
                            Console.Write("Interest Rate: ");
                            double rate = double.Parse(Console.ReadLine());
                            var sa = bank.CreateSavingsAccount(sc, sbal, rate);
                            Console.WriteLine($"✅ Savings account created successfully with Number {sa.AccountNumber}");
                        }
                        break;
                    case "6":
                        Console.Write("Customer ID: ");
                        int cid = int.Parse(Console.ReadLine());
                        var cc = bank.Customers.FirstOrDefault(x => x.CustomerID == cid);
                        if (cc != null)
                        {
                            Console.Write("Balance: ");
                            double cbal = double.Parse(Console.ReadLine());
                            Console.Write("Overdraft Limit: ");
                            double od = double.Parse(Console.ReadLine());
                            var ca = bank.CreateCurrentAccount(cc, cbal, od);
                            Console.WriteLine($"✅ Current account created successfully with Number {ca.AccountNumber}");
                        }
                        break;
                    case "7":
                        Console.Write("Customer ID: ");
                        int did = int.Parse(Console.ReadLine());
                        var dc = bank.Customers.FirstOrDefault(x => x.CustomerID == did);
                        Console.Write("Account Number: ");
                        int da = int.Parse(Console.ReadLine());
                        var accD = dc?.Accounts.FirstOrDefault(a => a.AccountNumber == da);
                        if (accD != null)
                        {
                            Console.Write("Amount: ");
                            double damt = double.Parse(Console.ReadLine());
                            accD.Deposit(damt);
                            Console.WriteLine("✅ Deposit completed successfully");
                        }
                        break;
                    case "8":
                        Console.Write("Customer ID: ");
                        int wid = int.Parse(Console.ReadLine());
                        var wc = bank.Customers.FirstOrDefault(x => x.CustomerID == wid);
                        Console.Write("Account Number: ");
                        int wa = int.Parse(Console.ReadLine());
                        var accW = wc?.Accounts.FirstOrDefault(a => a.AccountNumber == wa);
                        if (accW != null)
                        {
                            Console.Write("Amount: ");
                            double wamt = double.Parse(Console.ReadLine());
                            if (accW.Withdraw(wamt)) Console.WriteLine("✅ Withdrawal completed successfully");
                            else Console.WriteLine("❌ Withdrawal failed");
                        }
                        break;
                    case "9":
                        Console.Write("From Customer ID: ");
                        int fcid = int.Parse(Console.ReadLine());
                        var fc = bank.Customers.FirstOrDefault(x => x.CustomerID == fcid);
                        Console.Write("From Account: ");
                        int fa = int.Parse(Console.ReadLine());
                        var accF = fc?.Accounts.FirstOrDefault(a => a.AccountNumber == fa);
                        Console.Write("To Customer ID: ");
                        int tcid = int.Parse(Console.ReadLine());
                        var tc = bank.Customers.FirstOrDefault(x => x.CustomerID == tcid);
                        Console.Write("To Account: ");
                        int ta = int.Parse(Console.ReadLine());
                        var accT = tc?.Accounts.FirstOrDefault(a => a.AccountNumber == ta);
                        Console.Write("Amount: ");
                        double tAmt = double.Parse(Console.ReadLine());
                        if (Bank.Transfer(accF, accT, tAmt)) Console.WriteLine("✅ Transfer completed successfully");
                        else Console.WriteLine("❌ Transfer failed");
                        break;
                    case "10":
                        bank.BankReport();
                        break;
                    case "11":
                        Console.Write("Customer ID: ");
                        int hid = int.Parse(Console.ReadLine());
                        var hc = bank.Customers.FirstOrDefault(x => x.CustomerID == hid);
                        Console.Write("Account Number: ");
                        int ha = int.Parse(Console.ReadLine());
                        var accH = hc?.Accounts.FirstOrDefault(a => a.AccountNumber == ha);
                        if (accH != null)
                        {
                            Console.WriteLine($"--- History {accH.AccountNumber} ---");
                            foreach (var h in accH.TransactionHistory) Console.WriteLine(h);
                            Console.WriteLine("✅ Transaction history displayed successfully");
                        }
                        break;
                }
            }
        }
    }
}
