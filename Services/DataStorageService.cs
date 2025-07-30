using SwiftPay_Terminal.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SwiftPay_Terminal.Services
{
    /// <summary>
    /// Provides services for data persistence. It handles serialization and deserialization
    /// of the customer list to and from a JSON file.
    /// </summary>
    public class DataStorageService
    {
        private readonly string _filePath;

        /// <summary>
        /// Initializes the service with a path to the data file.
        /// </summary>
        /// <param name="fileName">The name of the JSON file to use for storage.</param>
        public DataStorageService(string fileName = "customers.json")
        {
            // Store the data file in the same directory as the executable
            _filePath = Path.Combine(AppContext.BaseDirectory, fileName);
        }

        /// <summary>
        /// Loads the list of customers from the JSON file.
        /// </summary>
        /// <returns>A generic List of Customer objects. Returns an empty list if the file doesn't exist.</returns>
        public List<Customer> LoadCustomers()
        {
            if (!File.Exists(_filePath))
            {
                return new List<Customer>(); // Return empty list if no file yet
            }

            try
            {
                var json = File.ReadAllText(_filePath);
                // Explicitly specify System.Text.Json.JsonSerializer to avoid ambiguity
                // with Newtonsoft.Json.
                return System.Text.Json.JsonSerializer.Deserialize<List<Customer>>(json) ?? new List<Customer>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading data: {ex.Message}");
                return new List<Customer>(); // Return empty list on error
            }
        }

        /// <summary>
        /// Saves the entire list of customers to the JSON file, overwriting the previous state.
        /// </summary>
        /// <param name="customers">The generic List of Customer objects to save.</param>
        public void SaveCustomers(List<Customer> customers)
        {
            try
            {
                var options = new System.Text.Json.JsonSerializerOptions { WriteIndented = true };

                var json = System.Text.Json.JsonSerializer.Serialize(customers, options);
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving data: {ex.Message}");
            }
        }
    }
}
