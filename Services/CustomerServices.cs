using System;
using System.Collections.Generic;
using System.Linq;
using SwiftPay_Terminal.Models;

namespace SwiftPay_Terminal.Services
{
    /// <summary>
    /// Provides services related to customer management, such as registration and login.
    /// </summary>
    public class CustomerService
    {
        private readonly List<Customer> _customers;
        private readonly DataStorageService _dataStorageService;

        public CustomerService(DataStorageService dataStorageService)
        {
            _dataStorageService = dataStorageService;
            _customers = _dataStorageService.LoadCustomers();
        }

        /// <summary>
        /// Registers a new customer in the system.
        /// </summary>
        /// <returns>The newly created Customer object, or null if registration fails.</returns>
        public Customer Register(string firstName, string lastName, string email, string password)
        {
            if (_customers.Any(c => c.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Error: An account with this email already exists.");
                return null;
            }

            try
            {
                var newCustomer = new Customer(firstName, lastName, email, password);
                _customers.Add(newCustomer);
                SaveChanges();
                return newCustomer;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Registration failed: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Logs in a customer.
        /// </summary>
        /// <returns>The Customer object on successful login, otherwise null.</returns>

        public Customer Login(string email, string password)
        {
            var customer = _customers.FirstOrDefault(c => c.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

            if (customer != null && customer.ValidatePassword(password))
            {
                return customer;
            }

            return null;
        }

        /// <summary>
        /// Saves the current state of the entire customer list to the persistent storage.
        /// </summary>
        public void SaveChanges()
        {
            _dataStorageService.SaveCustomers(_customers);
        }
    }
}
