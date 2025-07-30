using SwiftPay_Terminal.Models;
using System;
using System.Security.Cryptography;
using System.Text;
// We keep the specific using statement to make the attribute call cleaner.
using System.Text.Json.Serialization;

namespace SwiftPay_Terminal.Models
{
    /// <summary>
    /// Represents a customer of the bank. This class is an Abstract Data Type (ADT)
    /// that encapsulates all customer-related data and operations.
    /// </summary>
    public class Customer
    {
        // PROPERTIES
        public Guid CustomerId { get; }
        public string FirstName { get; }
        public string LastName { get; }
        public string Email { get; }
        public string PasswordHash { get; private set; }
        public DateTime CreatedDate { get; }
        public Account Account { get; }

        /// <summary>
        /// This constructor is specifically for the JSON deserializer.
        /// Newtonsoft.Json and System.Text.Json.
        /// </summary>
        [System.Text.Json.Serialization.JsonConstructor]
        public Customer(Guid customerId, string firstName, string lastName, string email, string passwordHash, DateTime createdDate, Account account)
        {
            CustomerId = customerId;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            PasswordHash = passwordHash;
            CreatedDate = createdDate;
            Account = account;
        }

        /// <summary>
        /// This overloaded constructor is for creating a brand new customer during registration.
        /// </summary>
        public Customer(string firstName, string lastName, string email, string password)
        {
            if (string.IsNullOrWhiteSpace(firstName)) throw new ArgumentException("First name cannot be empty.", nameof(firstName));
            if (string.IsNullOrWhiteSpace(lastName)) throw new ArgumentException("Last name cannot be empty.", nameof(lastName));
            if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email cannot be empty.", nameof(email));
            if (string.IsNullOrWhiteSpace(password)) throw new ArgumentException("Password cannot be empty.", nameof(password));

            CustomerId = Guid.NewGuid();
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            PasswordHash = HashPassword(password);
            CreatedDate = DateTime.UtcNow;
            Account = new Account(CustomerId);
        }

        public string GetFullName() => $"{FirstName} {LastName}";

        public bool ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password)) return false;
            var hashToCompare = HashPassword(password);
            return PasswordHash == hashToCompare;
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(hashedBytes).Replace("-", "").ToLowerInvariant();
            }
        }
    }
}
