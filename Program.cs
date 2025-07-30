using System;
using SwiftPay_Terminal.Models;
using SwiftPay_Terminal.Services;

namespace BankingApplication
{
    /// <summary>
    /// The main entry point for the console banking application.
    /// </summary>
    public class Program
    {
        private static readonly DataStorageService _dataStorageService = new DataStorageService();
        private static readonly CustomerService _customerService = new CustomerService(_dataStorageService);
        
        private static Customer _currentCustomer = null;

        public static void Main(string[] args)
        {
            Console.Title = "Console Banking App";
            bool exitApp = false;
            while (!exitApp)
            {
                if (_currentCustomer == null)
                {
                    ShowMainMenu(ref exitApp);
                }
                else
                {
                    ShowAuthenticatedMenu();
                }
            }
            Console.WriteLine("Thank you for using Console Bank. Goodbye!");
        }

        private static void ShowMainMenu(ref bool exitApp)
        {
            Console.WriteLine("\n--- Welcome to Console Bank ---");
            Console.WriteLine("1. Register New Account");
            Console.WriteLine("2. Login");
            Console.WriteLine("3. Exit");
            Console.Write("Select an option: ");

            switch (Console.ReadLine())
            {
                case "1":
                    HandleRegistration();
                    break;
                case "2":
                    HandleLogin();
                    break;
                case "3":
                    exitApp = true;
                    break;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }

        private static void ShowAuthenticatedMenu()
        {
            var accountService = new AccountService(_currentCustomer);

            Console.WriteLine($"\n--- Welcome, {_currentCustomer.GetFullName()} ---");
            Console.WriteLine("1. Deposit");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. View Balance");
            Console.WriteLine("4. View Transaction History");
            Console.WriteLine("5. Logout");
            Console.Write("Select an option: ");

            switch (Console.ReadLine())
            {
                case "1":
                    HandleDeposit(accountService);
                    break;
                case "2":
                    HandleWithdrawal(accountService);
                    break;
                case "3":
                    accountService.ViewBalance();
                    break;
                case "4":
                    accountService.ViewTransactionHistory();
                    break;
                case "5":
                    HandleLogout();
                    break;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }

        private static void HandleRegistration()
        {
            try
            {
                Console.WriteLine("\n--- New Customer Registration ---");
                Console.Write("Enter First Name: ");
                string firstName = Console.ReadLine() ?? "";
                Console.Write("Enter Last Name: ");
                string lastName = Console.ReadLine() ?? "";
                Console.Write("Enter Email Address: ");
                string email = Console.ReadLine() ?? "";
                Console.Write("Enter Password: ");
                string password = Console.ReadLine() ?? "";

                var newCustomer = _customerService.Register(firstName, lastName, email, password);
                if (newCustomer != null)
                {
                    Console.WriteLine("Registration successful! Please log in.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred during registration: {ex.Message}");
            }
        }

        private static void HandleLogin()
        {
            Console.WriteLine("\n--- Customer Login ---");
            Console.Write("Enter Email: ");
            string email = Console.ReadLine() ?? "";
            Console.Write("Enter Password: ");
            string password = Console.ReadLine() ?? "";

            _currentCustomer = _customerService.Login(email, password);

            if (_currentCustomer == null)
            {
                Console.WriteLine("Login failed. Please check your email and password.");
            }
            else
            {
                Console.WriteLine("Login successful!");
            }
        }

        private static void HandleLogout()
        {
            // The '?.' operator is compatible with older versions, so this line is fine.
            Console.WriteLine($"Logging out {_currentCustomer?.GetFullName()}.");
            _currentCustomer = null;
        }

        private static void HandleDeposit(AccountService accountService)
        {
            Console.Write("Enter amount to deposit: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                accountService.Deposit(amount);
                _customerService.SaveChanges();
            }
            else
            {
                Console.WriteLine("Invalid amount entered.");
            }
        }

        private static void HandleWithdrawal(AccountService accountService)
        {
            Console.Write("Enter amount to withdraw: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                accountService.Withdraw(amount);
                _customerService.SaveChanges();
            }
            else
            {
                Console.WriteLine("Invalid amount entered.");
            }
        }
    }
}
